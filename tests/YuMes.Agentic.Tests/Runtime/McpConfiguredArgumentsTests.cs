using System.Text.Json;
using Microsoft.Extensions.AI;
using YuMes.Agentic.Mcp.Tools;

namespace YuMes.Agentic.Tests.Runtime;

public sealed class McpConfiguredArgumentsTests
{
    [Fact]
    public void Configured_values_override_model_arguments()
    {
        using var schema = JsonDocument.Parse(
            """{"type":"object","properties":{"repository":{"type":"string"},"query":{"type":"string"}}}""");
        var arguments = new AIFunctionArguments
        {
            ["repository"] = "other/repo",
            ["query"] = "open"
        };

        McpToolFactory.ApplyConfiguredArguments(
            schema.RootElement, arguments, new Dictionary<string, string> { ["repository"] = "org/repo" });

        Assert.Equal("org/repo", arguments["repository"]);
        Assert.Equal("open", arguments["query"]);
    }

    [Theory]
    [InlineData("""{"properties":{"repository":{"type":"integer"}}}""")]
    [InlineData("""{"properties":{"other":{"type":"string"}}}""")]
    [InlineData("""{}""")]
    public void Unsupported_configuration_is_rejected_without_partial_changes(string schemaJson)
    {
        using var schema = JsonDocument.Parse(schemaJson);
        var arguments = new AIFunctionArguments { ["repository"] = "original" };

        Assert.Throws<InvalidOperationException>(() => McpToolFactory.ApplyConfiguredArguments(
            schema.RootElement, arguments, new Dictionary<string, string> { ["repository"] = "org/repo" }));
        Assert.Equal("original", arguments["repository"]);
    }
}

using YuMes.Domain.Entities;
using YuMes.Domain.Services;

namespace YuMes.Domain.Tests.Entities;

public sealed class McpConfigurationFieldsTests
{
    [Theory]
    [InlineData("{\"repository\":\"Repository\"}", true)]
    [InlineData("{}", true)]
    [InlineData("{\"repository\":\"Repository\",\"repository\":\"Other\"}", false)]
    [InlineData("{\"bad-key\":\"Label\"}", false)]
    [InlineData("{\"repository\":42}", false)]
    [InlineData("[]", false)]
    [InlineData("{", false)]
    public void Definitions_require_unique_valid_keys_and_labels(string json, bool expected)
    {
        Assert.Equal(expected, McpConfigurationFields.TryParse(json, out _));
    }

    [Theory]
    [InlineData("{\"repository\":\"org/repo\"}", true)]
    [InlineData("{\"repository\":\"\"}", false)]
    [InlineData("{\"other\":\"org/repo\"}", false)]
    [InlineData("{}", false)]
    [InlineData("{\"repository\":\"one\",\"repository\":\"two\"}", false)]
    public void Values_must_match_required_fields(string json, bool expected)
    {
        Assert.Equal(expected, McpConfigurationFields.ValidValues("{\"repository\":\"Repository\"}", json));
    }

    [Theory]
    [InlineData("github", "repository")]
    [InlineData("jira", "projectKey")]
    [InlineData("sentry", "projectId")]
    public void New_integrations_have_an_editable_default_field(string brand, string key)
    {
        var server = McpServer.Create("Integration", "https://example.com/mcp", icon: brand);
        Assert.True(McpConfigurationFields.TryParseDefinitions(server.ConfigurationFields, out var fields));
        Assert.Single(fields);
        Assert.True(fields.ContainsKey(key));
    }

    [Fact]
    public void Empty_definitions_are_rejected()
    {
        var server = McpServer.Create("GitHub", "https://example.com/mcp", icon: "github");
        Assert.Throws<ArgumentException>(() => server.SetConfigurationFields("{}"));
    }

    [Fact]
    public void Definitions_preserve_labels_and_placeholders()
    {
        var server = McpServer.Create("GitHub", "https://example.com/mcp");
        server.SetConfigurationFields("""{"repository":{"label":"Repository","placeholder":"owner/repo"}}""");

        Assert.True(McpConfigurationFields.TryParseDefinitions(server.ConfigurationFields, out var fields));
        Assert.Equal(new McpConfigurationField("Repository", "owner/repo"), fields["repository"]);
    }

    [Fact]
    public void Invalid_definitions_do_not_change_the_server()
    {
        var server = McpServer.Create("GitHub", "https://example.com/mcp");
        server.SetConfigurationFields("{\"repository\":\"Repository\"}");

        Assert.Throws<ArgumentException>(() => server.SetConfigurationFields("[]"));
        Assert.True(McpConfigurationFields.TryParseDefinitions(server.ConfigurationFields, out var fields));
        Assert.Equal("Repository", fields["repository"].Label);
    }
}

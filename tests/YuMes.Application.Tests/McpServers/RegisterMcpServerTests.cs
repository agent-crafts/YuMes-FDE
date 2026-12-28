using YuMes.Application.McpServers.Commands;
using YuMes.Domain.Enums;

namespace YuMes.Application.Tests.McpServers;

public sealed class RegisterMcpServerTests
{
    [Theory]
    [InlineData("{}")]
    [InlineData("[]")]
    [InlineData("{\"repository\":\"\"}")]
    public async Task Registration_requires_at_least_one_valid_configuration_field(string fields)
    {
        var handler = new RegisterMcpServerHandler(null!, null!);
        var command = new RegisterMcpServerCommand(
            "GitHub", "https://example.org/mcp", McpAuthenticationType.None, "github", fields);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Null(result);
    }
}

using YuMes.Application.McpServers.Commands;
using YuMes.Application.ProjectMcpServers.Models;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tests.ProjectMcpServers;

public sealed class ProjectMcpActivationRequirementsTests
{
    [Theory]
    [InlineData(false, false, false, IntegrationManagementResult.CredentialsRequired)]
    [InlineData(true, false, false, IntegrationManagementResult.CredentialsRequired)]
    [InlineData(true, true, true, IntegrationManagementResult.CredentialsRequired)]
    [InlineData(true, true, false, IntegrationManagementResult.Saved)]
    [InlineData(false, true, false, IntegrationManagementResult.Saved)]
    public void Authenticated_integrations_require_only_unexpired_credentials(
        bool configured, bool hasCredential, bool expired, IntegrationManagementResult expected)
    {
        var server = McpServer.Create("GitHub", "https://example.org/mcp", McpAuthenticationType.BearerToken);
        server.SetConfigurationFields("{\"repository\":\"Repository\"}");
        var item = new ProjectMcpServerItem(server.Id, server.Name, server.Icon, false,
            configured ? "{\"repository\":\"org/repo\"}" : "{}", server.AuthenticationType,
            hasCredential, expired ? DateTimeOffset.UtcNow.AddDays(-1) : null);

        Assert.Equal(expected, ProjectMcpActivationRequirements.Evaluate(server, item));
    }

    [Fact]
    public void Anonymous_integrations_do_not_require_credentials()
    {
        var server = McpServer.Create("Public", "https://example.org/mcp");
        var item = new ProjectMcpServerItem(server.Id, server.Name, server.Icon, false,
            "{}", server.AuthenticationType, false, null);

        Assert.Equal(IntegrationManagementResult.Saved, ProjectMcpActivationRequirements.Evaluate(server, item));
    }
}

using Mediator;
using Microsoft.Extensions.Logging;
using YuMes.Application.McpServers;
using YuMes.Application.ProjectMcpServers.Models;
using YuMes.Application.Projects.Helpers;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;
namespace YuMes.Application.ProjectMcpServers.Commands;

public sealed record TestProjectMcpConnectionCommand(Guid ProjectId, Guid ServerId) : ICommand<ProjectMcpOperationResult>;
public sealed class TestProjectMcpConnectionHandler(ProjectManagementAccess access, IProjectMcpServerRepository projects, IMcpServerRepository servers, ISecretProtector protector, ISender sender, ILogger<TestProjectMcpConnectionHandler> logger)
    : ICommandHandler<TestProjectMcpConnectionCommand, ProjectMcpOperationResult>
{
    public async ValueTask<ProjectMcpOperationResult> Handle(TestProjectMcpConnectionCommand command, CancellationToken token)
    {
        if (await access.GetAsync(command.ProjectId, token) is null) return ProjectMcpOperationResult.Missing();
        try
        {
            var item = await projects.GetAsync(command.ProjectId, command.ServerId, token);
            var server = await servers.GetByIdAsync(command.ServerId, token);
            if (item is null || server is null || !server.IsActive)
                return ProjectMcpOperationResult.Missing();

            var query = new DiscoverMcpToolsQuery(server.Endpoint, server.AuthenticationType, null, null);
            if (server.AuthenticationType != McpAuthenticationType.None)
            {
                if (!item.HasCredential || item.ExpiresAtUtc <= DateTimeOffset.UtcNow)
                    throw new UnauthorizedAccessException("Project credential is unavailable.");

                // The credential provider only resolves enabled integrations.
                if (!item.IsEnabled)
                    return new(false, "Enable the integration before testing its saved credential.");

                var credential = await StoredMcpCredentialProvider.ReadAsync(projects, protector, command.ProjectId,
                    command.ServerId, new Uri(server.Endpoint), token);
                query = query with { Credential = credential, ExpiresAtUtc = item.ExpiresAtUtc };
            }

            var tools = await sender.Send(query, token);
            var count = tools.Count;
            return new(true, $"{count} tools discovered.");
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("Project MCP connection test failed: {ErrorType}", ex.GetType().Name);
            return new(false, ex is UnauthorizedAccessException
                ? "The project credential is unavailable, expired or unauthorized."
                : "Check the integration endpoint, project credentials and connectivity, then try again.");
        }
    }
}

using Mediator;
using YuMes.Agentic.Mcp.Authentication;
using YuMes.Application.Consts;
using YuMes.Application.McpServers.Helpers;
using YuMes.Application.ProjectMcpServers.Models;
using YuMes.Application.Projects.Helpers;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;
namespace YuMes.Application.ProjectMcpServers.Commands;

public sealed record SaveProjectMcpCredentialCommand(Guid ProjectId, Guid ServerId, string? BearerToken,
    string? Username, string? Password, string? ApiKeyHeader, string? ApiKey, DateOnly? ExpirationDate, bool IsValid) : ICommand<ProjectMcpOperationResult>
{
    public override string ToString() => nameof(SaveProjectMcpCredentialCommand);
}
public sealed class SaveProjectMcpCredentialHandler(ProjectManagementAccess access, IProjectMcpServerRepository projects, IMcpServerRepository servers, ISecretProtector protector, IUnitOfWork work)
    : ICommandHandler<SaveProjectMcpCredentialCommand, ProjectMcpOperationResult>
{
    public async ValueTask<ProjectMcpOperationResult> Handle(SaveProjectMcpCredentialCommand command, CancellationToken token)
    {
        if (await access.GetAsync(command.ProjectId, token) is null) return ProjectMcpOperationResult.Missing();
        var item = await projects.GetAsync(command.ProjectId, command.ServerId, token);
        if (item is null) return ProjectMcpOperationResult.Missing();
        McpCredential? credential = item.AuthenticationType switch
        {
            McpAuthenticationType.BearerToken when command.BearerToken is not null => new BearerCredential(command.BearerToken),
            McpAuthenticationType.Basic when command.Username is not null && command.Password is not null => new BasicCredential(command.Username, command.Password),
            McpAuthenticationType.ApiKey when command.ApiKeyHeader is not null && command.ApiKey is not null => new ApiKeyCredential(command.ApiKeyHeader, command.ApiKey),
            _ => null
        };
        DateTimeOffset? expiration = command.ExpirationDate is { } date ? new DateTimeOffset(date.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero) : null;
        var saved = command.IsValid && credential is not null && await work.ExecuteAsync(async ct =>
        {
            var server = await servers.GetByIdAsync(command.ServerId, ct);
            if (server is null || !server.IsActive ||
                !McpCredentialValidation.IsValid(server.AuthenticationType, credential, expiration))
                return false;

            var config = await projects.GetTrackedAsync(command.ProjectId, command.ServerId, ct);
            if (config is null)
            {
                if (!await projects.SetAsync(command.ProjectId, command.ServerId, false, item.ConfigurationValues, ct))
                {
                    return false;
                }

                config = await projects.GetTrackedAsync(command.ProjectId, command.ServerId, ct);
                if (config is null)
                {
                    return false;
                }
            }
            var endpoint = new Uri(server.Endpoint);
            var protectedCredential = McpCredentialProtection.Protect(protector, command.ProjectId, command.ServerId,
                endpoint.AbsoluteUri, server.AuthenticationType, credential);
            config.ConfigureCredential(protectedCredential, expiration);
            return true;
        }, true, _ => false, token);
        return new(saved, saved ? (item.HasCredential ? SaveProjectMcpCredentialCommandMessages.CredentialUpdated : SaveProjectMcpCredentialCommandMessages.CredentialSaved) :
            SaveProjectMcpCredentialCommandMessages.UnableUpdateCredentialsCheckAuthentication);
    }
}

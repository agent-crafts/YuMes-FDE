using YuMes.Application.Consts;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.McpServers.Models;

public sealed record McpToolSyncAvailability(bool CanSync, string? Reason = null, bool NeedsCredentialConfiguration = false)
{
    public static McpToolSyncAvailability Evaluate(McpServer server, Guid? selectedProjectId,
        Guid? activeProjectId, ProjectMcpServerItem? integration, bool isOwner)
    {
        if (!isOwner) return new(false, McpToolSyncAvailabilityMessages.WorkspaceOwnersSyncTools);
        if (server.AuthenticationType == McpAuthenticationType.None) return new(true);
        if (selectedProjectId is null)
            return new(false, McpToolSyncAvailabilityMessages.SelectWorkspaceProjectAddCredentials);
        if (integration?.HasCredential != true)
            return new(false, McpToolSyncAvailabilityMessages.AddCredentialsConfigurationsSyncingTools, true);
        if (integration.ExpiresAtUtc is { } expiration && expiration <= DateTimeOffset.UtcNow)
            return new(false, McpToolSyncAvailabilityMessages.UpdateExpiredCredentialsConfigurationsSyncing, true);
        // Stored MCP discovery resolves credentials from the active workspace project.
        // Never silently sync with another project's credentials.
        if (selectedProjectId != activeProjectId)
            return new(false, McpToolSyncAvailabilityMessages.SwitchActiveWorkspaceProjectProject);
        return new(true);
    }
}

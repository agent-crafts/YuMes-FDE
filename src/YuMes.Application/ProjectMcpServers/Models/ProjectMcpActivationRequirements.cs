using YuMes.Application.McpServers.Commands;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProjectMcpServers.Models;

public static class ProjectMcpActivationRequirements
{
    public static IntegrationManagementResult Evaluate(McpServer server, ProjectMcpServerItem integration)
    {
        if (!McpConfigurationFields.ValidValues(server.ConfigurationFields, integration.ConfigurationValues))
        {
            return IntegrationManagementResult.ConfigurationRequired;
        }

        if (server.AuthenticationType != McpAuthenticationType.None &&
            (!integration.HasCredential || integration.ExpiresAtUtc <= DateTimeOffset.UtcNow))
        {
            return IntegrationManagementResult.CredentialsRequired;
        }

        return IntegrationManagementResult.Saved;
    }
}

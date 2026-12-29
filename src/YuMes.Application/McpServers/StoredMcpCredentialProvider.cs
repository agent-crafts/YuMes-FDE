using System.Security.Cryptography;
using System.Text.Json;
using YuMes.Agentic.Mcp.Authentication;
using YuMes.Agentic.Mcp;
using YuMes.Application.Consts;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.McpServers;

internal sealed class StoredMcpCredentialProvider(
    IProjectMcpServerRepository servers,
    YuMes.Domain.Services.IApplicationContext application,
    ISecretProtector protector,
    IUserRepository users,
    IProjectRepository projects) : IMcpCredentialProvider
{
    public async Task<McpCredential> GetCredentialAsync(
        McpConnectionOptions connection,
        CancellationToken cancellationToken = default)
    {
        var parts = connection.CredentialReference?.Split(':');
        if (parts is null || parts.Length != 2 ||
            !Guid.TryParse(parts[0], out var projectId) || projectId == Guid.Empty ||
            !Guid.TryParse(parts[1], out var serverId) || serverId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(StoredMcpCredentialProviderMessages.InvalidMCPCredentialReference);
        }

        if (application.UserId is not Guid userId)
        {
            throw new UnauthorizedAccessException(StoredMcpCredentialProviderMessages.UnavailableCredential);
        }

        var user = await users.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsActive ||
            (user.Role != UserRole.Owner && !await projects.IsAssignedAsync(projectId, userId, cancellationToken)))
        {
            throw new UnauthorizedAccessException(StoredMcpCredentialProviderMessages.UnavailableCredential);
        }

        return await ReadAsync(servers, protector, projectId, serverId, connection.Endpoint, cancellationToken);
    }

    internal static async Task<McpCredential> ReadAsync(IProjectMcpServerRepository servers, ISecretProtector protector,
        Guid projectId, Guid serverId, Uri expectedEndpoint, CancellationToken cancellationToken)
    {
        var server = await servers.GetCredentialAsync(projectId, serverId, cancellationToken);
        var endpoint = expectedEndpoint.AbsoluteUri;

        if (server is null ||
            server.AuthenticationType is not (
                McpAuthenticationType.BearerToken or McpAuthenticationType.Basic or McpAuthenticationType.ApiKey) ||
            server.ProtectedCredential is null ||
            server.ExpiresAtUtc <= DateTimeOffset.UtcNow ||
            !Uri.TryCreate(server.Endpoint, UriKind.Absolute, out var storedEndpoint) ||
            !string.Equals(storedEndpoint.AbsoluteUri, endpoint, StringComparison.Ordinal))
            throw new UnauthorizedAccessException(StoredMcpCredentialProviderMessages.UnavailableCredential);

        try
        {
            var purpose = $"mcp:{projectId:D}:{serverId:D}:{endpoint}";
            if (server.AuthenticationType == McpAuthenticationType.BearerToken)
                return new BearerCredential(protector.Unprotect(server.ProtectedCredential, purpose));

            var payload = protector.Unprotect(server.ProtectedCredential, $"{purpose}:{server.AuthenticationType}");
            return server.AuthenticationType switch
            {
                McpAuthenticationType.Basic => JsonSerializer.Deserialize<BasicCredential>(payload)
                    ?? throw new UnauthorizedAccessException(StoredMcpCredentialProviderMessages.UnavailableCredential),
                McpAuthenticationType.ApiKey => JsonSerializer.Deserialize<ApiKeyCredential>(payload)
                    ?? throw new UnauthorizedAccessException(StoredMcpCredentialProviderMessages.UnavailableCredential),
                _ => throw new UnauthorizedAccessException(StoredMcpCredentialProviderMessages.UnavailableCredential)
            };
        }
        catch (Exception ex) when (ex is CryptographicException or JsonException)
        {
            throw new UnauthorizedAccessException(StoredMcpCredentialProviderMessages.UnavailableCredential);
        }
    }
}

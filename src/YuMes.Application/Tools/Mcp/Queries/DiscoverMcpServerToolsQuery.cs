using Mediator;
using YuMes.Agentic.Mcp.Authentication;
using YuMes.Agentic.Mcp;
using YuMes.Application.Consts;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Application.Tools.Mcp.Queries;

public sealed record DiscoverMcpServerToolsQuery(McpServer Server, Guid? ProjectId = null) : IQuery<IReadOnlyList<McpToolMetadata>>;

public sealed class DiscoverMcpServerToolsHandler(
    IMcpToolDiscovery discovery,
    IMcpCredentialProvider? credentialProvider = null)
    : IQueryHandler<DiscoverMcpServerToolsQuery, IReadOnlyList<McpToolMetadata>>
{
    public async ValueTask<IReadOnlyList<McpToolMetadata>> Handle(
        DiscoverMcpServerToolsQuery query,
        CancellationToken token)
    {
        var server = query.Server;
        if (!Uri.TryCreate(server.Endpoint, UriKind.Absolute, out var endpoint))
            throw new ArgumentException(DiscoverMcpServerToolsQueryMessages.ConfiguredMCPEndpointInvalid, nameof(query));

        if (server.AuthenticationType == McpAuthenticationType.None)
            return await discovery.DiscoverAsync(new McpConnectionOptions(endpoint), cancellationToken: token);

        if (server.AuthenticationType is not (
            McpAuthenticationType.BearerToken or McpAuthenticationType.Basic or McpAuthenticationType.ApiKey) ||
            credentialProvider is null)
            throw new UnauthorizedAccessException(DiscoverMcpServerToolsQueryMessages.MCPCredentialUnavailableExpired);

        if (query.ProjectId is not Guid projectId || projectId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(DiscoverMcpServerToolsQueryMessages.ProjectRequiredStoredMCPCredentials);
        }

        var connection = new McpConnectionOptions(endpoint, $"{projectId:D}:{server.Id:D}");

        return await discovery.DiscoverAsync(connection, credentialProvider, token);
    }
}

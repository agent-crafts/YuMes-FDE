using Mediator;
using YuMes.Agentic.Mcp;
using YuMes.Application.Agents.Helpers;
using YuMes.Application.Consts;
using YuMes.Application.McpServers.Models;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.McpServers.Queries;

public sealed record DiscoverCatalogIntegrationToolsQuery(
    Guid ServerId,
    McpCredentialInput? Credentials = null,
    DateTimeOffset? ExpiresAtUtc = null,
    McpServerConnectionSettings? ExpectedConnection = null) : IQuery<IReadOnlyList<McpToolMetadata>?>
{
    public override string ToString() => nameof(DiscoverCatalogIntegrationToolsQuery);
}

public sealed class DiscoverCatalogIntegrationToolsHandler(
    ISender sender,
    IApplicationContext application,
    IUserRepository users) : IQueryHandler<DiscoverCatalogIntegrationToolsQuery, IReadOnlyList<McpToolMetadata>?>
{
    public async ValueTask<IReadOnlyList<McpToolMetadata>?> Handle(
        DiscoverCatalogIntegrationToolsQuery query,
        CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(application, users, token))
        {
            throw new UnauthorizedAccessException(DiscoverCatalogIntegrationToolsQueryMessages.WorkspaceOwnersDiscoverCatalogTools);
        }

        var server = await sender.Send(new GetMcpServerQuery(query.ServerId), token);
        if (server is null || !server.IsActive)
        {
            return null;
        }

        if (query.ExpectedConnection is not null &&
            query.ExpectedConnection != new McpServerConnectionSettings(server.Endpoint, server.AuthenticationType))
        {
            return null;
        }

        var discovery = new DiscoverMcpToolsQuery(
            server.Endpoint, server.AuthenticationType, null, query.ExpiresAtUtc)
        {
            Credential = query.Credentials?.Create(server.AuthenticationType)
        };

        return await sender.Send(discovery, token);
    }
}

using Mediator;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Agents.Queries;

public sealed record GetAgentToolAssignmentCatalogQuery(Guid AgentId) : IQuery<AgentToolAssignmentCatalog>;
public sealed record AgentToolAssignmentOption(
    Guid Id, string DisplayName, string Description, ToolType Type,
    Guid? IntegrationId, string? IntegrationName, bool Assigned);
public sealed record AgentToolAssignmentCatalog(IReadOnlyList<AgentToolAssignmentOption> Tools, IReadOnlyList<YuMes.Domain.Entities.McpServer> Integrations);

public sealed class GetAgentToolAssignmentCatalogHandler(IToolRepository tools,
    IMcpToolRepository mcpTools, IMcpServerRepository servers)
    : IQueryHandler<GetAgentToolAssignmentCatalogQuery, AgentToolAssignmentCatalog>
{
    public async ValueTask<AgentToolAssignmentCatalog> Handle(GetAgentToolAssignmentCatalogQuery query, CancellationToken token)
    {
        var integrations = (await servers.ListByStatusAsync(enabled: null, token)).OrderBy(s => s.Name).ToArray();
        var serversById = integrations.ToDictionary(server => server.Id);
        var remotes = await mcpTools.ListByServerIdsAsync(serversById.Keys.ToArray(), token);
        var lookup = remotes.ToDictionary(remote => remote.ToolId, remote => serversById[remote.McpServerId]);
        var options = (await tools.ListAsync(token)).Where(t => t.IsActive && (t.Type == ToolType.Native || lookup.ContainsKey(t.Id)))
            .OrderBy(t => t.DisplayName, StringComparer.OrdinalIgnoreCase).ThenBy(t => t.Id)
            .Select(t => new AgentToolAssignmentOption(
                t.Id, t.DisplayName, t.Description, t.Type,
                lookup.GetValueOrDefault(t.Id)?.Id, lookup.GetValueOrDefault(t.Id)?.Name, t.IsAllowed(query.AgentId))).ToArray();
        return new(options, integrations);
    }
}

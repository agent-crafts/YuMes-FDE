using Mediator;
using YuMes.Application.Agents.Queries;
using YuMes.Application.Projects.Helpers;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.ProjectAgentTools.Queries;

public sealed record GetProjectAgentToolCatalogQuery(Guid ProjectId, Guid AgentId)
    : IQuery<AgentToolAssignmentCatalog?>;

public sealed class GetProjectAgentToolCatalogHandler(
    ProjectManagementAccess access,
    IProjectAgentRepository agents,
    IProjectAgentToolRepository assignments,
    IProjectMcpServerRepository integrations,
    ISender sender)
    : IQueryHandler<GetProjectAgentToolCatalogQuery, AgentToolAssignmentCatalog?>
{
    public async ValueTask<AgentToolAssignmentCatalog?> Handle(
        GetProjectAgentToolCatalogQuery query,
        CancellationToken token)
    {
        if (await access.GetAsync(query.ProjectId, token) is null)
        {
            return null;
        }

        var agent = await agents.GetTrackedAsync(query.ProjectId, query.AgentId, token);
        if (agent is null)
        {
            return null;
        }

        var statuses = await assignments.ListStatusesAsync(agent.Id, token);
        var enabledIntegrations = (await integrations.ListAsync(query.ProjectId, token))
            .Where(integration => integration.IsEnabled)
            .Select(integration => integration.ServerId)
            .ToHashSet();
        var catalog = await sender.Send(new GetAgentToolAssignmentCatalogQuery(query.AgentId), token);
        var activeIntegrations = catalog.Integrations.Where(integration => integration.IsActive &&
            enabledIntegrations.Contains(integration.Id)).Select(integration => integration.Id).ToHashSet();
        var options = catalog.Tools
            .Where(tool => tool.Type == ToolType.Native ||
                (tool.IntegrationId.HasValue && activeIntegrations.Contains(tool.IntegrationId.Value)))
            .Select(tool => tool with { Assigned = statuses.ContainsKey(tool.Id) })
            .ToArray();

        return new AgentToolAssignmentCatalog(options, catalog.Integrations
            .Where(integration => integration.IsActive && enabledIntegrations.Contains(integration.Id)).ToArray());
    }
}

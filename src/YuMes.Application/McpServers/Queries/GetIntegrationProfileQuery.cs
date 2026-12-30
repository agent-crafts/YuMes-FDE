using Mediator;
using YuMes.Application.McpServers.Models;
using YuMes.Application.ProjectMcpServers.Queries;
using YuMes.Application.Projects.Queries;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.McpServers.Queries;

public sealed record GetIntegrationProfileQuery(Guid ServerId, Guid? ProjectId, bool IsOwner)
    : IQuery<IntegrationProfile?>;

public sealed record IntegrationAssignedAgent(
    Guid Id, string Name, string DisciplineName, int? ActiveVersionNumber, string? ActiveModel);

public sealed record IntegrationProfile(McpServer Server, Project? Project, ProjectMcpServerItem? Integration,
    IReadOnlyList<McpTool>? RemoteTools, IReadOnlyList<Tool>? ToolDetails,
    McpToolSyncAvailability SyncAvailability, IReadOnlyList<IntegrationAssignedAgent>? AssignedAgents = null,
    bool HasReferencedTools = false);

public sealed class GetIntegrationProfileHandler(
    ISender sender, IApplicationContext application, IAgentRepository agents,
    IProjectAgentRepository projectAgents, IProjectAgentToolRepository projectTools,
    IMcpToolRepository remoteTools, IToolRepository tools)
    : IQueryHandler<GetIntegrationProfileQuery, IntegrationProfile?>
{
    public async ValueTask<IntegrationProfile?> Handle(GetIntegrationProfileQuery query, CancellationToken token)
    {
        var server = await sender.Send(new GetMcpServerQuery(query.ServerId), token);
        if (server is null) return null;
        var project = query.ProjectId.HasValue
            ? await sender.Send(new GetManageableProjectQuery(query.ProjectId), token)
            : null;
        if (project is null && query.ProjectId.HasValue) return null;
        var integration = project is null ? null
            : await sender.Send(new GetProjectMcpServerQuery(project.Id, server.Id), token);
        var sync = McpToolSyncAvailability.Evaluate(server, project?.Id, application.ProjectId, integration, query.IsOwner);
        if (!query.IsOwner && project is null) return new(server, null, null, null, null, sync);
        var catalog = await sender.Send(new ListMcpServerToolsQuery(server.Id), token);
        var assignedAgents = await GetAssignedAgentsAsync(catalog.Select(row => row.Detail), project?.Id, token);
        var hasReferencedTools = false;
        if (query.IsOwner)
        {
            var registeredTools = await remoteTools.ListByServerIdAsync(server.Id, token);
            var referenced = await tools.GetReferencedIdsAsync(registeredTools.Select(tool => tool.ToolId).ToArray(), token);
            hasReferencedTools = referenced.Count > 0;
        }

        return new(server, project, integration, catalog.Select(row => row.RemoteTool).ToArray(),
            catalog.Select(row => row.Detail).ToArray(), sync, assignedAgents, hasReferencedTools);
    }

    private async Task<IReadOnlyList<IntegrationAssignedAgent>> GetAssignedAgentsAsync(
        IEnumerable<Tool> tools, Guid? projectId, CancellationToken token)
    {
        var permissions = tools.Where(tool => tool.IsActive)
            .SelectMany(tool => tool.Permissions.Select(permission => new { permission.AgentId, ToolId = tool.Id }))
            .Distinct()
            .ToArray();
        if (permissions.Length == 0)
        {
            return [];
        }

        var agentIds = permissions.Select(permission => permission.AgentId).Distinct().ToArray();
        var catalogAgents = (await agents.ListWithVersionsAsync(agentIds, token))
            .Where(agent => agent.IsActive)
            .ToDictionary(agent => agent.Id);
        if (projectId is null)
        {
            var assignedIds = permissions.Select(permission => permission.AgentId).ToHashSet();
            return (await agents.ListAsync(token))
                .Where(agent => assignedIds.Contains(agent.Id) && catalogAgents.ContainsKey(agent.Id))
                .Select(agent => new IntegrationAssignedAgent(
                    agent.Id, agent.Name, agent.DisciplineName, agent.ActiveVersionNumber, agent.ActiveModel))
                .OrderBy(agent => agent.Name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        var assignments = await projectAgents.ListTrackedForAgentsAsync(projectId.Value, agentIds, token);
        var toolAssignments = await projectTools.ListTrackedForAgentsAsync(assignments.Select(a => a.Id).ToArray(), token);
        var allowed = permissions.Select(permission => (permission.AgentId, permission.ToolId)).ToHashSet();
        var assignmentsById = assignments.Where(a => catalogAgents.ContainsKey(a.AgentId)).ToDictionary(a => a.Id);
        var assignedAgentIds = toolAssignments
            .Where(tool => assignmentsById.ContainsKey(tool.ProjectAgentId) &&
                allowed.Contains((assignmentsById[tool.ProjectAgentId].AgentId, tool.ToolId)))
            .Select(tool => assignmentsById[tool.ProjectAgentId].AgentId)
            .ToHashSet();

        return (await agents.ListForProjectAsync(projectId.Value, token))
            .Where(agent => assignedAgentIds.Contains(agent.Id))
            .Select(agent => new IntegrationAssignedAgent(
                agent.Id, agent.Name, agent.DisciplineName, agent.ActiveVersionNumber, agent.ActiveModel))
            .OrderBy(agent => agent.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}

using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.ProjectAgentTools.Helpers;

internal static class InitializeProjectAgentTools
{
    internal static async Task EnableAsync(
        IReadOnlyCollection<ProjectAgent> agents,
        IToolRepository tools,
        IProjectAgentToolRepository assignments,
        CancellationToken token)
    {
        if (agents.Count == 0)
        {
            return;
        }

        var catalog = await tools.ListAsync(token);
        var agentIds = agents.Select(agent => agent.Id).ToArray();
        var existing = (await assignments.ListTrackedForAgentsAsync(agentIds, token))
            .ToDictionary(assignment => (assignment.ProjectAgentId, assignment.ToolId));

        foreach (var agent in agents)
        {
            foreach (var tool in catalog.Where(tool => tool.IsActive && tool.IsAllowed(agent.AgentId)))
            {
                if (!existing.TryGetValue((agent.Id, tool.Id), out var assignment))
                {
                    assignment = ProjectAgentTool.Create(agent.Id, tool.Id);
                    assignments.Add(assignment);
                }

                assignment.Enable();
            }
        }
    }
}

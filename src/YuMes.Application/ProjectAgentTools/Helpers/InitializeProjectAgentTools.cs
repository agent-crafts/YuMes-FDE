using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.ProjectAgentTools.Helpers;

internal static class InitializeProjectAgentTools
{
    internal static async Task EnableAsync(
        ProjectAgent agent, IToolRepository tools, IProjectAgentToolRepository assignments, CancellationToken token)
    {
        var catalog = await tools.ListAsync(token);
        foreach (var tool in catalog.Where(tool => tool.IsActive && tool.IsAllowed(agent.AgentId)))
        {
            var assignment = await assignments.GetTrackedAsync(agent.Id, tool.Id, token);
            if (assignment is null)
            {
                assignment = ProjectAgentTool.Create(agent.Id, tool.Id);
                assignments.Add(assignment);
            }

            assignment.Enable();
        }
    }
}

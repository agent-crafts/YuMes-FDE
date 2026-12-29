using Mediator;
using YuMes.Application.Projects.Helpers;
using YuMes.Application.Tools.Commands;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.ProjectAgentTools.Commands;

public enum ProjectAgentToolOperation { Add, Remove }

public sealed record ManageProjectAgentToolCommand(
    Guid ProjectId,
    Guid AgentId,
    IReadOnlyCollection<Guid> ToolIds,
    ProjectAgentToolOperation Operation,
    string? ConfirmationName = null) : ICommand<ToolManagementResult>;

public sealed class ManageProjectAgentToolHandler(
    ProjectManagementAccess access,
    IProjectAgentRepository agents,
    IProjectAgentToolRepository assignments,
    IToolRepository tools,
    IMcpToolRepository remoteTools,
    IUnitOfWork work)
    : ICommandHandler<ManageProjectAgentToolCommand, ToolManagementResult>
{
    public async ValueTask<ToolManagementResult> Handle(
        ManageProjectAgentToolCommand command,
        CancellationToken token)
    {
        if (command.ProjectId == Guid.Empty || command.AgentId == Guid.Empty ||
            command.ToolIds.Count == 0 || command.ToolIds.Contains(Guid.Empty) ||
            !Enum.IsDefined(command.Operation) ||
            (command.Operation == ProjectAgentToolOperation.Remove && command.ToolIds.Count != 1))
        {
            return ToolManagementResult.Invalid;
        }

        return await work.ExecuteAsync(async ct =>
        {
            if (await access.GetAsync(command.ProjectId, ct) is null)
            {
                return ToolManagementResult.ProjectChanged;
            }

            var agent = await agents.GetTrackedAsync(command.ProjectId, command.AgentId, ct);
            var ids = command.ToolIds.Distinct().ToArray();
            var selected = await tools.ListTrackedByIdsAsync(ids, ct);
            if (agent is null || selected.Count != ids.Length)
            {
                return ToolManagementResult.NotFound;
            }

            var existing = (await assignments.ListTrackedForAgentsAsync([agent.Id], ct))
                .ToDictionary(assignment => assignment.ToolId);

            if (command.Operation == ProjectAgentToolOperation.Remove)
            {
                var tool = selected[0];
                if (!existing.TryGetValue(tool.Id, out var assignment))
                {
                    return ToolManagementResult.AgentToolNotFound;
                }

                if (!string.Equals(tool.DisplayName, command.ConfirmationName, StringComparison.Ordinal))
                {
                    return ToolManagementResult.ConfirmationMismatch;
                }

                assignments.Remove(assignment);
                return ToolManagementResult.Saved;
            }

            if (selected.Any(tool => !tool.IsActive || existing.ContainsKey(tool.Id)))
            {
                return ToolManagementResult.Invalid;
            }

            var mcpToolIds = selected.Where(tool => tool.Type == ToolType.Mcp)
                .Select(tool => tool.Id)
                .ToArray();
            if (mcpToolIds.Length > 0)
            {
                var available = await remoteTools.ListAvailableToolIdsForProjectAsync(command.ProjectId, mcpToolIds, ct);
                if (mcpToolIds.Any(id => !available.Contains(id)))
                {
                    return ToolManagementResult.Invalid;
                }
            }

            foreach (var tool in selected)
            {
                var assignment = ProjectAgentTool.Create(agent.Id, tool.Id);
                assignment.Enable();
                assignments.Add(assignment);
            }

            return ToolManagementResult.Saved;
        }, ToolManagementResult.Saved, _ => ToolManagementResult.Conflict, token);
    }
}

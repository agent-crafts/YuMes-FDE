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
    Guid ToolId,
    ProjectAgentToolOperation Operation,
    string? ConfirmationName = null) : ICommand<ToolManagementResult>;

public sealed class ManageProjectAgentToolHandler(
    ProjectManagementAccess access,
    IProjectAgentRepository agents,
    IProjectAgentToolRepository assignments,
    IToolRepository tools,
    IMcpToolRepository remoteTools,
    IMcpServerRepository servers,
    IProjectMcpServerRepository integrations,
    IUnitOfWork work)
    : ICommandHandler<ManageProjectAgentToolCommand, ToolManagementResult>
{
    public async ValueTask<ToolManagementResult> Handle(
        ManageProjectAgentToolCommand command,
        CancellationToken token)
    {
        if (command.ProjectId == Guid.Empty || command.AgentId == Guid.Empty || command.ToolId == Guid.Empty ||
            !Enum.IsDefined(command.Operation))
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
            var tool = await tools.GetByIdAsync(command.ToolId, ct);
            if (agent is null || tool is null)
            {
                return ToolManagementResult.NotFound;
            }

            var assignment = await assignments.GetTrackedAsync(agent.Id, tool.Id, ct);
            if (command.Operation == ProjectAgentToolOperation.Remove)
            {
                if (assignment is null)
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

            if (!tool.IsActive || assignment is not null)
            {
                return ToolManagementResult.Invalid;
            }

            if (tool.Type == ToolType.Mcp)
            {
                var remote = await remoteTools.GetByToolIdAsync(tool.Id, ct);
                if (remote is null ||
                    await servers.GetByIdAsync(remote.McpServerId, ct) is not { IsActive: true } ||
                    await integrations.GetAsync(command.ProjectId, remote.McpServerId, ct) is not { IsEnabled: true })
                {
                    return ToolManagementResult.Invalid;
                }
            }

            assignment = ProjectAgentTool.Create(agent.Id, tool.Id);
            assignment.Enable();
            assignments.Add(assignment);
            return ToolManagementResult.Saved;
        }, ToolManagementResult.Saved, _ => ToolManagementResult.Conflict, token);
    }
}

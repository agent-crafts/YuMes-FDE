using YuMes.Application.ProjectAgentTools.Helpers;
using Mediator;
using YuMes.Application.Projects.Helpers;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.ProjectAgents.Commands;

public sealed record EnableProjectAgentsCommand(Guid ProjectId, Guid[] AgentIds) : ICommand<AgentSaveResult>;

public sealed class EnableProjectAgentsHandler(
    ProjectManagementAccess access,
    IAgentRepository agents,
    IProjectAgentRepository assignments,
    IToolRepository tools,
    IProjectAgentToolRepository projectAgentTools,
    IUnitOfWork work) : ICommandHandler<EnableProjectAgentsCommand, AgentSaveResult>
{
    public async ValueTask<AgentSaveResult> Handle(EnableProjectAgentsCommand command, CancellationToken token)
    {
        if (command.ProjectId == Guid.Empty || command.AgentIds is not { Length: > 0 and <= 100 } ||
            command.AgentIds.Contains(Guid.Empty))
        {
            return AgentSaveResult.InvalidTransition;
        }

        return await work.ExecuteAsync(async ct =>
        {
            if (await access.GetAsync(command.ProjectId, ct) is null)
            {
                return AgentSaveResult.NotFound;
            }

            var agentIds = command.AgentIds.Distinct().ToArray();
            var agentsById = (await agents.ListWithVersionsAsync(agentIds, ct)).ToDictionary(agent => agent.Id);
            if (agentsById.Count != agentIds.Length || agentsById.Values.Any(agent => !agent.IsActive))
            {
                return AgentSaveResult.NotFound;
            }

            var assignmentsByAgent = (await assignments.ListTrackedForAgentsAsync(command.ProjectId, agentIds, ct))
                .ToDictionary(assignment => assignment.AgentId);
            var selections = new List<(ProjectAgent? Assignment, Agent Agent, AgentVersion? Source)>();
            foreach (var id in agentIds)
            {
                var agent = agentsById[id];
                var assignment = assignmentsByAgent.GetValueOrDefault(id);
                var source = agent.Versions.SingleOrDefault(version => version.Status == AgentVersionStatus.Active);
                if ((assignment is null || assignment.Versions.Count == 0) &&
                    (source is null || !source.HasConfiguredModel))
                {
                    return AgentSaveResult.InvalidTransition;
                }

                selections.Add((assignment, agent, source));
            }

            var agentsToInitialize = new List<ProjectAgent>();
            foreach (var (existing, agent, source) in selections)
            {
                var assignment = existing ?? ProjectAgent.Create(command.ProjectId, agent.Id);
                if (existing is null)
                {
                    assignments.Add(assignment);
                }

                if (assignment.Versions.Count == 0)
                {
                    assignment.InitializeVersion(source!);
                    agentsToInitialize.Add(assignment);
                }

                assignment.Enable();
            }

            await InitializeProjectAgentTools.EnableAsync(agentsToInitialize, tools, projectAgentTools, ct);

            return AgentSaveResult.Saved;
        }, AgentSaveResult.Saved, _ => AgentSaveResult.Conflict, token);
    }
}

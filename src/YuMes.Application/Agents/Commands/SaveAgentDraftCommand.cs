using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Enums;
using YuMes.Application.ProjectAgents.Commands;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Agents.Commands;

public sealed record SaveAgentDraftCommand(
    Guid AgentId,
    Guid? VersionId,
    string Instructions,
    string Model,
    decimal? Temperature,
    Guid? ProjectId,
    ModelReasoningEffort? ReasoningEffort = null) : ICommand<SaveAgentDraftResult>;

public sealed record SaveAgentDraftResult(AgentSaveResult Status);

public sealed class SaveAgentDraftHandler(
    ISender sender,
    AgentVersionScopeAccess scopeAccess)
    : ICommandHandler<SaveAgentDraftCommand, SaveAgentDraftResult>
{
    public async ValueTask<SaveAgentDraftResult> Handle(SaveAgentDraftCommand command, CancellationToken token)
    {
        if (!OpenAIModelSettings.IsValid(command.Model, command.ReasoningEffort, command.Temperature))
        {
            return new(AgentSaveResult.InvalidTransition);
        }

        var scope = await scopeAccess.ResolveExplicitAsync(command.ProjectId, token);

        if (scope is null)
        {
            return new(AgentSaveResult.NotFound);
        }

        var projectId = scope.Project?.Id;
        var (agentId, versionId, instructions, model, temperature, _, effort) = command;
        ICommand<AgentSaveResult> save = (projectId, versionId) switch
        {
            (Guid project, Guid version) =>
                new UpdateProjectAgentDraftCommand(project, agentId, version, instructions, model, temperature, effort),
            (Guid project, null) => new AddProjectAgentDraftCommand(project, agentId, instructions, model, temperature, effort),
            (null, Guid version) => new UpdateAgentDraftCommand(agentId, version, instructions, model, temperature, effort),
            _ => new AddAgentDraftCommand(agentId, instructions, model, temperature, effort)
        };

        return new(await sender.Send(save, token));
    }
}

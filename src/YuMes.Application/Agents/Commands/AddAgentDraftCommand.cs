using YuMes.Application.ModelConfigurations;
using YuMes.Domain.Enums;
using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Services;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Agents.Commands;

public sealed record AddAgentDraftCommand(
    Guid AgentId,
    string Instructions,
    string Model,
    decimal? Temperature,
    ModelReasoningEffort? ReasoningEffort = null) : ICommand<AgentSaveResult>;

public sealed class AddAgentDraftHandler(
    IAgentRepository agents,
    IModelConfigurationRepository models,
    IUnitOfWork work,
    IUserRepository users,
    IApplicationContext context)
    : ICommandHandler<AddAgentDraftCommand, AgentSaveResult>
{
    public async ValueTask<AgentSaveResult> Handle(AddAgentDraftCommand command, CancellationToken token)
        => await work.ExecuteAsync(
            async ct =>
            {
                if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct))
                {
                    return AgentSaveResult.NotFound;
                }

                if (!await ModelConfigurationAccess.SupportsAsync(
                        models, command.Model, command.ReasoningEffort, command.Temperature, ct))
                {
                    return AgentSaveResult.InvalidTransition;
                }

                var agent = await agents.GetByIdAsync(command.AgentId, ct);

                if (agent is null)
                {
                    return AgentSaveResult.NotFound;
                }

                agent.AddDraft(command.Instructions, command.Model, command.Temperature, command.ReasoningEffort);
                return AgentSaveResult.Saved;
            },
            AgentSaveResult.Saved,
            failure => failure == PersistenceFailure.DuplicateAgentName
                ? AgentSaveResult.DuplicateName
                : AgentSaveResult.Conflict,
            token);
}

using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ModelConfigurations.Commands;

public sealed record SetModelAvailabilityCommand(Guid Id, bool IsEnabled, string? ConfirmationName) : ICommand<ModelConfigurationSaveResult>;

public sealed class SetModelAvailabilityHandler(
    IModelConfigurationRepository models, IUserRepository users, IApplicationContext context, IUnitOfWork work)
    : ICommandHandler<SetModelAvailabilityCommand, ModelConfigurationSaveResult>
{
    public async ValueTask<ModelConfigurationSaveResult> Handle(
        SetModelAvailabilityCommand command, CancellationToken token) =>
        await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct))
            {
                return ModelConfigurationSaveResult.NotFound;
            }

            var model = await models.GetByIdAsync(command.Id, ct);
            if (model is null)
            {
                return ModelConfigurationSaveResult.NotFound;
            }

            if (!string.Equals(model.ModelId, command.ConfirmationName, StringComparison.Ordinal))
            {
                return ModelConfigurationSaveResult.Invalid;
            }

            model.SetEnabled(command.IsEnabled);
            return ModelConfigurationSaveResult.Saved;
        }, ModelConfigurationSaveResult.Saved, _ => ModelConfigurationSaveResult.Conflict, token);
}

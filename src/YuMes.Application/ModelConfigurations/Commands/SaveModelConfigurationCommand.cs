using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ModelConfigurations.Commands;

public enum ModelConfigurationSaveResult { Saved, NotFound, Duplicate, Invalid, Conflict }

public sealed record SaveModelConfigurationCommand(
    Guid? Id, ModelProvider Provider, string ModelId, string DisplayName,
    ModelReasoningEffort[] Efforts, ModelTemperatureSupport TemperatureSupport, bool IsEnabled)
    : ICommand<ModelConfigurationSaveResult>;

public sealed class SaveModelConfigurationHandler(
    IModelConfigurationRepository models, IUserRepository users, IApplicationContext context, IUnitOfWork work)
    : ICommandHandler<SaveModelConfigurationCommand, ModelConfigurationSaveResult>
{
    public async ValueTask<ModelConfigurationSaveResult> Handle(
        SaveModelConfigurationCommand command, CancellationToken token) =>
        await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct))
            {
                return ModelConfigurationSaveResult.NotFound;
            }

            if (string.IsNullOrWhiteSpace(command.ModelId))
            {
                return ModelConfigurationSaveResult.Invalid;
            }

            var existing = await models.FindAsync(command.Provider, command.ModelId.Trim(), ct);
            if (existing is not null && existing.Id != command.Id)
            {
                return ModelConfigurationSaveResult.Duplicate;
            }

            var model = command.Id.HasValue ? await models.GetByIdAsync(command.Id.Value, ct) : null;
            if (command.Id.HasValue && model is null)
            {
                return ModelConfigurationSaveResult.NotFound;
            }

            if (model is not null && (model.Provider != command.Provider || model.ModelId != command.ModelId.Trim()))
            {
                return ModelConfigurationSaveResult.Invalid;
            }

            try
            {
                if (model is null)
                {
                    models.Add(ModelConfiguration.Create(command.Provider, command.ModelId, command.DisplayName,
                        command.Efforts, command.TemperatureSupport, command.IsEnabled));
                }
                else
                {
                    model.Update(command.DisplayName, command.Efforts, command.TemperatureSupport, command.IsEnabled);
                }
            }
            catch (ArgumentException)
            {
                return ModelConfigurationSaveResult.Invalid;
            }

            return ModelConfigurationSaveResult.Saved;
        }, ModelConfigurationSaveResult.Saved, _ => ModelConfigurationSaveResult.Conflict, token);
}

using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProviderModels.Commands;

public enum ProviderModelSaveResult { Saved, NotFound, Duplicate, Invalid, Conflict }

public sealed record SaveProviderModelCommand(
    Guid? Id, ModelProvider Provider, string ModelId, string DisplayName,
    ModelReasoningEffort[] Efforts, ModelTemperatureSupport TemperatureSupport)
    : ICommand<ProviderModelSaveResult>;

public sealed class SaveProviderModelHandler(
    IProviderModelRepository models, IUserRepository users, IApplicationContext context, IUnitOfWork work)
    : ICommandHandler<SaveProviderModelCommand, ProviderModelSaveResult>
{
    public async ValueTask<ProviderModelSaveResult> Handle(
        SaveProviderModelCommand command, CancellationToken token) =>
        await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct))
            {
                return ProviderModelSaveResult.NotFound;
            }

            if (string.IsNullOrWhiteSpace(command.ModelId))
            {
                return ProviderModelSaveResult.Invalid;
            }

            var existing = await models.FindAsync(command.Provider, command.ModelId.Trim(), ct);
            if (existing is not null && existing.Id != command.Id)
            {
                return ProviderModelSaveResult.Duplicate;
            }

            var model = command.Id.HasValue ? await models.GetByIdAsync(command.Id.Value, ct) : null;
            if (command.Id.HasValue && model is null)
            {
                return ProviderModelSaveResult.NotFound;
            }

            if (model is not null && (model.Provider != command.Provider || model.ModelId != command.ModelId.Trim()))
            {
                return ProviderModelSaveResult.Invalid;
            }

            try
            {
                if (model is null)
                {
                    models.Add(ProviderModel.Create(command.Provider, command.ModelId, command.DisplayName,
                        command.Efforts, command.TemperatureSupport, isEnabled: true));
                }
                else
                {
                    model.Update(command.DisplayName, command.Efforts, command.TemperatureSupport, model.IsEnabled);
                }
            }
            catch (ArgumentException)
            {
                return ProviderModelSaveResult.Invalid;
            }

            return ProviderModelSaveResult.Saved;
        }, ProviderModelSaveResult.Saved, _ => ProviderModelSaveResult.Conflict, token);
}

using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProviderModels.Commands;

public sealed record SetProviderModelAvailabilityCommand(Guid Id, bool IsEnabled, string? ConfirmationName) : ICommand<ProviderModelSaveResult>;

public sealed class SetProviderModelAvailabilityHandler(
    IProviderModelRepository models, IUserRepository users, IApplicationContext context, IUnitOfWork work)
    : ICommandHandler<SetProviderModelAvailabilityCommand, ProviderModelSaveResult>
{
    public async ValueTask<ProviderModelSaveResult> Handle(
        SetProviderModelAvailabilityCommand command, CancellationToken token) =>
        await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct))
            {
                return ProviderModelSaveResult.NotFound;
            }

            var model = await models.GetByIdAsync(command.Id, ct);
            if (model is null)
            {
                return ProviderModelSaveResult.NotFound;
            }

            if (!string.Equals(model.ModelId, command.ConfirmationName, StringComparison.Ordinal))
            {
                return ProviderModelSaveResult.Invalid;
            }

            model.SetEnabled(command.IsEnabled);
            return ProviderModelSaveResult.Saved;
        }, ProviderModelSaveResult.Saved, _ => ProviderModelSaveResult.Conflict, token);
}

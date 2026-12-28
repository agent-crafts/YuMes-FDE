using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProviderModels.Commands;

public enum ProviderModelDeleteResult { Deleted, NotFound, InUse, ConfirmationMismatch, Conflict }

public sealed record DeleteProviderModelCommand(Guid Id, string? ConfirmationModelId)
    : ICommand<ProviderModelDeleteResult>;

public sealed class DeleteProviderModelHandler(
    IProviderModelRepository models,
    IUserRepository users,
    IApplicationContext context,
    IUnitOfWork work)
    : ICommandHandler<DeleteProviderModelCommand, ProviderModelDeleteResult>
{
    public async ValueTask<ProviderModelDeleteResult> Handle(
        DeleteProviderModelCommand command,
        CancellationToken token) =>
        await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct))
            {
                return ProviderModelDeleteResult.NotFound;
            }

            var model = await models.GetByIdAsync(command.Id, ct);
            if (model is null)
            {
                return ProviderModelDeleteResult.NotFound;
            }

            if (!string.Equals(model.ModelId, command.ConfirmationModelId, StringComparison.Ordinal))
            {
                return ProviderModelDeleteResult.ConfirmationMismatch;
            }

            if (await models.IsReferencedAsync(model.ModelId, ct))
            {
                return ProviderModelDeleteResult.InUse;
            }

            model.SoftDelete();
            return ProviderModelDeleteResult.Deleted;
        }, ProviderModelDeleteResult.Deleted, _ => ProviderModelDeleteResult.Conflict, token);
}

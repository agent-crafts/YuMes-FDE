using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ModelConfigurations.Commands;

public enum ModelConfigurationDeleteResult { Deleted, NotFound, InUse, ConfirmationMismatch, Conflict }

public sealed record DeleteModelConfigurationCommand(Guid Id, string? ConfirmationModelId)
    : ICommand<ModelConfigurationDeleteResult>;

public sealed class DeleteModelConfigurationHandler(
    IModelConfigurationRepository models,
    IUserRepository users,
    IApplicationContext context,
    IUnitOfWork work)
    : ICommandHandler<DeleteModelConfigurationCommand, ModelConfigurationDeleteResult>
{
    public async ValueTask<ModelConfigurationDeleteResult> Handle(
        DeleteModelConfigurationCommand command,
        CancellationToken token) =>
        await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct))
            {
                return ModelConfigurationDeleteResult.NotFound;
            }

            var model = await models.GetByIdAsync(command.Id, ct);
            if (model is null)
            {
                return ModelConfigurationDeleteResult.NotFound;
            }

            if (!string.Equals(model.ModelId, command.ConfirmationModelId, StringComparison.Ordinal))
            {
                return ModelConfigurationDeleteResult.ConfirmationMismatch;
            }

            if (await models.IsReferencedAsync(model.ModelId, ct))
            {
                return ModelConfigurationDeleteResult.InUse;
            }

            models.Remove(model);
            return ModelConfigurationDeleteResult.Deleted;
        }, ModelConfigurationDeleteResult.Deleted, _ => ModelConfigurationDeleteResult.Conflict, token);
}

using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tools.Commands;

public sealed record DeleteToolCommand(Guid Id, string? ConfirmationName) : ICommand<ToolManagementResult>;

public sealed class DeleteToolHandler(
    IToolRepository repository,
    IUnitOfWork work,
    IApplicationContext context,
    IUserRepository users) : ICommandHandler<DeleteToolCommand, ToolManagementResult>
{
    public async ValueTask<ToolManagementResult> Handle(DeleteToolCommand command, CancellationToken token)
    {
        return await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct))
            {
                return ToolManagementResult.Forbidden;
            }

            var tool = await repository.GetByIdAsync(command.Id, ct);
            if (tool is null)
            {
                return ToolManagementResult.NotFound;
            }

            if (!string.Equals(tool.DisplayName, command.ConfirmationName, StringComparison.Ordinal))
            {
                return ToolManagementResult.ConfirmationMismatch;
            }

            var referenced = await repository.GetReferencedIdsAsync([tool.Id], ct);
            if (referenced.Contains(tool.Id))
            {
                return ToolManagementResult.InUse;
            }

            tool.SoftDelete();
            return ToolManagementResult.Saved;
        }, ToolManagementResult.Saved, _ => ToolManagementResult.Conflict, token);
    }
}

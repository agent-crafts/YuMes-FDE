using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Services;
using Mediator;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Commands;

public sealed record RenameToolCommand(Guid Id, string? DisplayName) : ICommand<ToolManagementResult>;

public sealed class RenameToolHandler(IToolRepository repository, IUnitOfWork work, IApplicationContext context, IUserRepository users) : ICommandHandler<RenameToolCommand, ToolManagementResult>
{
    public async ValueTask<ToolManagementResult> Handle(RenameToolCommand command, CancellationToken token)
    {
        var (id, displayName) = command;
        if (string.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length > YuMes.Domain.Entities.Tool.DisplayNameLimit)
            return ToolManagementResult.Invalid;
        return await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct)) return ToolManagementResult.Forbidden;
            var tool = await repository.GetByIdAsync(id, ct);
            if (tool is null || !tool.IsActive) return ToolManagementResult.NotFound;
            tool.Rename(displayName.Trim());
            return ToolManagementResult.Saved;
        }, ToolManagementResult.Saved, _ => ToolManagementResult.Conflict, token);
    }
}

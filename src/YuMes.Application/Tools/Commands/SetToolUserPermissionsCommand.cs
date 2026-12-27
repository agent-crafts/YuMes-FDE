using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Services;
using Mediator;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Commands;

public sealed record SetToolUserPermissionsCommand(Guid Id, IReadOnlyCollection<UserRole> Roles) : ICommand<SetToolPermissionsResult>;

public sealed class SetToolUserPermissionsHandler(IToolRepository repository, IUnitOfWork work, IApplicationContext context, IUserRepository users) : ICommandHandler<SetToolUserPermissionsCommand, SetToolPermissionsResult>
{
    public async ValueTask<SetToolPermissionsResult> Handle(SetToolUserPermissionsCommand command, CancellationToken token)
    {
        var (id, roles) = command;
        if (roles.Any(role => !Enum.IsDefined(role))) return SetToolPermissionsResult.Invalid;
        return await work.ExecuteAsync(async ct =>
        {
            if (!await CatalogAgentAccess.IsOwnerAsync(context, users, ct)) return SetToolPermissionsResult.NotFound;
            var tool = await repository.GetByIdAsync(id, ct);
            if (tool is null) return SetToolPermissionsResult.NotFound;
            tool.SetUserPermissions(roles);
            return SetToolPermissionsResult.Saved;
        }, SetToolPermissionsResult.Saved, _ => SetToolPermissionsResult.Conflict, token);
    }
}

using Mediator;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.AiUsage;

public sealed record GetMyAiUsageQuery : IQuery<AiUsageStatus?>;

public sealed class GetMyAiUsageHandler(IAiUsageRepository usage, IApplicationContext context)
    : IQueryHandler<GetMyAiUsageQuery, AiUsageStatus?>
{
    public async ValueTask<AiUsageStatus?> Handle(GetMyAiUsageQuery query, CancellationToken token) =>
        context.UserId is Guid id
            ? await usage.GetAsync(id, DateOnly.FromDateTime(DateTime.UtcNow), token)
            : null;
}

public sealed record GetUserAiUsageQuery(Guid UserId) : IQuery<AiUsageStatus?>;

public sealed class GetUserAiUsageHandler(
    IAiUsageRepository usage, IUserRepository users, IApplicationContext context)
    : IQueryHandler<GetUserAiUsageQuery, AiUsageStatus?>
{
    public async ValueTask<AiUsageStatus?> Handle(GetUserAiUsageQuery query, CancellationToken token)
    {
        if (context.UserId is not Guid ownerId ||
            await users.GetByIdAsync(ownerId, token) is not { IsActive: true, Role: UserRole.Owner })
        {
            return null;
        }

        return await usage.GetAsync(query.UserId, DateOnly.FromDateTime(DateTime.UtcNow), token);
    }
}

public sealed record UpdateUserAiUsageCommand(Guid UserId, int DailyLimit, bool Enabled, bool ResetToday)
    : ICommand<bool>;

public sealed class UpdateUserAiUsageHandler(IAiUsageRepository usage, IApplicationContext context)
    : ICommandHandler<UpdateUserAiUsageCommand, bool>
{
    public async ValueTask<bool> Handle(UpdateUserAiUsageCommand command, CancellationToken token)
    {
        if (context.UserId is not Guid ownerId)
        {
            return false;
        }

        DateOnly? resetDate = command.ResetToday ? DateOnly.FromDateTime(DateTime.UtcNow) : null;
        return await usage.UpdateAsync(ownerId, command.UserId, command.DailyLimit, command.Enabled, resetDate, token);
    }
}

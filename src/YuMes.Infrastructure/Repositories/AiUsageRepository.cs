using System.Data;
using Microsoft.EntityFrameworkCore;
using YuMes.Domain.AiUsage;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Infrastructure.Persistence;

namespace YuMes.Infrastructure.Repositories;

internal sealed class AiUsageRepository(YuMesDbContext context) : IAiUsageRepository
{
    public async Task<AiUsageStatus?> GetAsync(Guid userId, DateOnly date, CancellationToken token)
    {
        if (!await context.Users.AnyAsync(u => u.Id == userId, token))
        {
            return null;
        }

        var policy = await context.Set<AiUsagePolicy>().AsNoTracking()
            .SingleOrDefaultAsync(p => p.UserId == userId, token);
        var used = await context.Set<AiUsageEntry>().CountAsync(e => e.UserId == userId && e.UsageDate == date, token);
        return new(policy?.DailyLimit ?? AiUsagePolicy.DefaultDailyLimit, used, policy?.Enabled ?? true, date);
    }

    public async Task<Guid?> TryReserveAsync(Guid userId, DateOnly date, CancellationToken token)
    {
        // The user row serializes reservations and administrative resets across application instances.
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, token);
        var user = await LockUserAsync(userId, token);
        if (user is not { IsActive: true })
        {
            return null;
        }

        var status = await GetAsync(userId, date, token);
        if (status is null || !status.Enabled || status.Remaining == 0)
        {
            return null;
        }

        var entry = new AiUsageEntry { Id = Guid.NewGuid(), UserId = userId, UsageDate = date };
        context.Add(entry);
        await context.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return entry.Id;
    }

    public Task ReleaseAsync(Guid reservationId, CancellationToken token) =>
        context.Set<AiUsageEntry>().Where(e => e.Id == reservationId).ExecuteDeleteAsync(token);

    public async Task<bool> UpdateAsync(
        Guid ownerId, Guid userId, int limit, bool enabled, DateOnly? resetDate, CancellationToken token)
    {
        if (limit is < 0 or > AiUsagePolicy.MaximumDailyLimit)
        {
            return false;
        }

        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, token);
        var target = await LockUserAsync(userId, token);
        var authorized = await context.Users.AnyAsync(u =>
            u.Id == ownerId && u.IsActive && u.Role == UserRole.Owner, token);

        if (target is null || !authorized)
        {
            return false;
        }

        var policy = await context.Set<AiUsagePolicy>().FindAsync([userId], token);
        if (policy is null)
        {
            context.Add(new AiUsagePolicy { UserId = userId, DailyLimit = limit, Enabled = enabled });
        }
        else
        {
            policy.DailyLimit = limit;
            policy.Enabled = enabled;
        }

        if (resetDate is DateOnly date)
        {
            await context.Set<AiUsageEntry>().Where(e => e.UserId == userId && e.UsageDate == date)
                .ExecuteDeleteAsync(token);
        }

        await context.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return true;
    }

    private Task<User?> LockUserAsync(Guid userId, CancellationToken token) =>
        context.Users.FromSqlInterpolated($"SELECT * FROM users WHERE id = {userId} FOR UPDATE")
            .AsNoTracking().SingleOrDefaultAsync(token);
}

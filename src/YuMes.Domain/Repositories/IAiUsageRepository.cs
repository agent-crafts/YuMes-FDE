namespace YuMes.Domain.Repositories;

public sealed record AiUsageStatus(int DailyLimit, int Used, bool Enabled, DateOnly Date)
{
    public int Remaining => Math.Max(0, DailyLimit - Used);
}

public interface IAiUsageRepository
{
    Task<AiUsageStatus?> GetAsync(Guid userId, DateOnly date, CancellationToken token);
    Task<Guid?> TryReserveAsync(Guid userId, DateOnly date, CancellationToken token);
    Task ReleaseAsync(Guid reservationId, CancellationToken token);
    Task<bool> UpdateAsync(Guid ownerId, Guid userId, int limit, bool enabled, DateOnly? resetDate,
        CancellationToken token);
}

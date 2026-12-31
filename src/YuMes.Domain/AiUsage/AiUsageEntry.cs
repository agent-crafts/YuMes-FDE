namespace YuMes.Domain.AiUsage;

// A reservation counts immediately. Failed executions release their own entry.
public sealed class AiUsageEntry
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateOnly UsageDate { get; set; }
}

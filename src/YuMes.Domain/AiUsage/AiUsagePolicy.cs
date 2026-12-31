namespace YuMes.Domain.AiUsage;

public sealed class AiUsagePolicy
{
    public const int DefaultDailyLimit = 20;
    public const int MaximumDailyLimit = 10000;

    public Guid UserId { get; set; }
    public int DailyLimit { get; set; } = DefaultDailyLimit;
    public bool Enabled { get; set; } = true;
}

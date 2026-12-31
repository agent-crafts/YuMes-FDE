namespace YuMes.Application.AiUsage;

// Tracks successful model calls until the enclosing HTTP request has produced a result.
public sealed class AiUsageReservations
{
    private readonly List<Guid> entries = [];
    public IReadOnlyList<Guid> Entries => entries;
    public void Add(Guid id) => entries.Add(id);
}

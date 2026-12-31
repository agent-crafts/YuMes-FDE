using YuMes.Agentic.Core;
using YuMes.Application.AiUsage;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.AiUsage;

public sealed class QuotaAgentRunnerTests
{
    private static readonly AgentRunRequest Request = new()
    {
        Agent = new AgentDefinition("Test", "Answer the question."),
        Input = "Hello"
    };

    [Fact]
    public async Task Successful_calls_share_the_same_user_allowance()
    {
        var usage = new FakeUsage { Limit = 2 };
        var inner = new FakeRunner();
        var reservations = new AiUsageReservations();
        var runner = new QuotaAgentRunner(inner, usage, new Context(Guid.NewGuid()), reservations);

        await runner.RunAsync(Request);
        await runner.RunAsync(Request with { Input = "Another feature" });
        await Assert.ThrowsAsync<AiUsageDeniedException>(() => runner.RunAsync(Request));

        Assert.Equal(2, inner.Calls);
        Assert.Equal(2, reservations.Entries.Count);
        Assert.Equal(2, usage.Entries.Count);
    }

    [Fact]
    public async Task Failed_runs_release_their_reservation()
    {
        var usage = new FakeUsage();
        var inner = new FakeRunner { Fail = true };
        var reservations = new AiUsageReservations();
        var runner = new QuotaAgentRunner(inner, usage, new Context(Guid.NewGuid()), reservations);

        await Assert.ThrowsAsync<InvalidOperationException>(() => runner.RunAsync(Request));

        Assert.Empty(usage.Entries);
        Assert.Empty(reservations.Entries);
    }

    [Fact]
    public async Task Empty_results_release_their_reservation()
    {
        var usage = new FakeUsage();
        var runner = new QuotaAgentRunner(
            new FakeRunner { Output = "" }, usage, new Context(Guid.NewGuid()), new AiUsageReservations());

        await runner.RunAsync(Request);

        Assert.Empty(usage.Entries);
    }

    [Fact]
    public async Task Missing_identity_and_denied_access_never_run_the_model()
    {
        var usage = new FakeUsage { Enabled = false };
        var inner = new FakeRunner();
        var runner = new QuotaAgentRunner(inner, usage, new Context(null), new AiUsageReservations());

        await Assert.ThrowsAsync<AiUsageDeniedException>(() => runner.RunAsync(Request));
        runner = new QuotaAgentRunner(inner, usage, new Context(Guid.NewGuid()), new AiUsageReservations());
        await Assert.ThrowsAsync<AiUsageDeniedException>(() => runner.RunAsync(Request));

        Assert.Equal(0, inner.Calls);
        Assert.Empty(usage.Entries);
    }

    private sealed record Context(Guid? UserId) : IApplicationContext;

    private sealed class FakeRunner : IAgentRunner
    {
        public int Calls { get; private set; }
        public bool Fail { get; init; }
        public string Output { get; init; } = "Answer";

        public Task<AgentRunResponse> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Fail
                ? Task.FromException<AgentRunResponse>(new InvalidOperationException())
                : Task.FromResult(new AgentRunResponse(Output));
        }

        public Task<AgentRunResponse<T>> RunAsync<T>(
            AgentRunRequest request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private sealed class FakeUsage : IAiUsageRepository
    {
        public int Limit { get; init; } = 20;
        public bool Enabled { get; init; } = true;
        public HashSet<Guid> Entries { get; } = [];

        public Task<AiUsageStatus?> GetAsync(Guid userId, DateOnly date, CancellationToken token) =>
            Task.FromResult<AiUsageStatus?>(new(Limit, Entries.Count, Enabled, date));

        public Task<Guid?> TryReserveAsync(Guid userId, DateOnly date, CancellationToken token)
        {
            if (!Enabled || Entries.Count >= Limit)
            {
                return Task.FromResult<Guid?>(null);
            }

            var id = Guid.NewGuid();
            Entries.Add(id);
            return Task.FromResult<Guid?>(id);
        }

        public Task ReleaseAsync(Guid reservationId, CancellationToken token)
        {
            Entries.Remove(reservationId);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAsync(
            Guid ownerId, Guid userId, int limit, bool enabled, DateOnly? resetDate, CancellationToken token) =>
            throw new NotSupportedException();
    }
}

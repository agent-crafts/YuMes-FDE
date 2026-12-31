using YuMes.Agentic.Core;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.AiUsage;

public sealed class AiUsageDeniedException : Exception
{
    public AiUsageDeniedException() : base("AI access is disabled or your daily message limit has been reached. The daily limit resets at 00:00 UTC.")
    {
    }
}

// Applied by the host to every model run, including previews and Ask YuMes.
public sealed class QuotaAgentRunner(
    IAgentRunner inner,
    IAiUsageRepository usage,
    IApplicationContext context,
    AiUsageReservations reservations) : IAgentRunner
{
    public async Task<AgentRunResponse> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
    {
        var reservation = await ReserveAsync(cancellationToken);
        try
        {
            var response = await inner.RunAsync(request, cancellationToken);
            if (string.IsNullOrWhiteSpace(response.Output))
            {
                await usage.ReleaseAsync(reservation, CancellationToken.None);
            }
            else
            {
                reservations.Add(reservation);
            }

            return response;
        }
        catch
        {
            await usage.ReleaseAsync(reservation, CancellationToken.None);
            throw;
        }
    }

    public async Task<AgentRunResponse<T>> RunAsync<T>(
        AgentRunRequest request, CancellationToken cancellationToken = default)
    {
        var reservation = await ReserveAsync(cancellationToken);
        try
        {
            var response = await inner.RunAsync<T>(request, cancellationToken);
            if (response.Output is null)
            {
                await usage.ReleaseAsync(reservation, CancellationToken.None);
            }
            else
            {
                reservations.Add(reservation);
            }

            return response;
        }
        catch
        {
            await usage.ReleaseAsync(reservation, CancellationToken.None);
            throw;
        }
    }

    private async Task<Guid> ReserveAsync(CancellationToken token)
    {
        if (context.UserId is not Guid userId || userId == Guid.Empty)
        {
            throw new AiUsageDeniedException();
        }

        var date = DateOnly.FromDateTime(DateTime.UtcNow);
        return await usage.TryReserveAsync(userId, date, token) ?? throw new AiUsageDeniedException();
    }
}

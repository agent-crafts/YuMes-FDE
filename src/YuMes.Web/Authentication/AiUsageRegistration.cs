using YuMes.Agentic.Core;
using YuMes.Application.AiUsage;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Web.Authentication;

internal static class AiUsageRegistration
{
    public static void AddAiUsageLimits(this IServiceCollection services)
    {
        // Keep the SDK independent of users and quotas while wrapping its registered runner in the host.
        var registration = services.Single(descriptor => descriptor.ServiceType == typeof(IAgentRunner));
        var runnerType = registration.ImplementationType
            ?? throw new InvalidOperationException("The agent runner must be registered by AddAgenticAI.");
        services.Remove(registration);
        services.AddScoped<AiUsageReservations>();
        services.AddScoped<IAgentRunner>(provider => new QuotaAgentRunner(
            (IAgentRunner)ActivatorUtilities.CreateInstance(provider, runnerType),
            provider.GetRequiredService<IAiUsageRepository>(),
            provider.GetRequiredService<IApplicationContext>(),
            provider.GetRequiredService<AiUsageReservations>()));
    }
}

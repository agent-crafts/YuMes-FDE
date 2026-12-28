using YuMes.Domain.Repositories;

namespace YuMes.Application.ProviderModels.Queries;

public sealed record ProviderModelProfile(
    ProviderModelDetails Model,
    IReadOnlyList<ProviderModelAgentSummary> Agents,
    IReadOnlyList<ProviderModelProjectAgentSummary> ProjectAgents,
    bool IsReferenced);


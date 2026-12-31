using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Repositories;

public interface IProviderModelRepository : IGenericRepository<ProviderModel>
{
    Task<IReadOnlyList<ProviderModel>> ListModelsAsync(bool enabledOnly, CancellationToken token);
    Task<ProviderModel?> FindAsync(ModelProvider provider, string modelId, CancellationToken token);
    Task<IReadOnlyDictionary<string, int>> CountAgentsUsingModelsAsync(CancellationToken token);
    Task<bool> IsReferencedAsync(string modelId, CancellationToken token);
    Task<IReadOnlyList<ProviderModelAgentSummary>> ListAgentsUsingModelAsync(
        string modelId, CancellationToken token);
    Task<IReadOnlyList<ProviderModelProjectAgentSummary>> ListProjectAgentsUsingModelAsync(
        string modelId, CancellationToken token);
}

public sealed record ProviderModelAgentSummary(
    Guid Id, string Name, int VersionCount, int? ActiveVersionNumber)
{
    public string? DisciplineName { get; init; }
}

public sealed record ProviderModelProjectAgentSummary(
    Guid AgentId, Guid ProjectId, string AgentName, string ProjectName, int VersionCount, int? ActiveVersionNumber)
{
    public string? DisciplineName { get; init; }
}

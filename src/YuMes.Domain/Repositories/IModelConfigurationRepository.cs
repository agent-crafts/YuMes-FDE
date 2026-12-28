using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Repositories;

public interface IModelConfigurationRepository : IGenericRepository<ModelConfiguration>
{
    Task<IReadOnlyList<ModelConfiguration>> ListModelsAsync(bool enabledOnly, CancellationToken token);
    Task<ModelConfiguration?> FindAsync(ModelProvider provider, string modelId, CancellationToken token);
    Task<IReadOnlyDictionary<string, int>> CountAgentsUsingModelsAsync(CancellationToken token);
    Task<bool> IsReferencedAsync(string modelId, CancellationToken token);
    Task<IReadOnlyList<ModelConfigurationAgentSummary>> ListAgentsUsingModelAsync(
        string modelId, CancellationToken token);
    Task<IReadOnlyList<ModelConfigurationProjectAgentSummary>> ListProjectAgentsUsingModelAsync(
        string modelId, CancellationToken token);
}

public sealed record ModelConfigurationAgentSummary(
    Guid Id, string Name, int VersionCount, int? ActiveVersionNumber);

public sealed record ModelConfigurationProjectAgentSummary(
    Guid AgentId, Guid ProjectId, string AgentName, string ProjectName, int VersionCount, int? ActiveVersionNumber);

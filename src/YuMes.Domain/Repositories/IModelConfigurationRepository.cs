using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Repositories;

public interface IModelConfigurationRepository : IGenericRepository<ModelConfiguration>
{
    Task<IReadOnlyList<ModelConfiguration>> ListModelsAsync(bool enabledOnly, CancellationToken token);
    Task<ModelConfiguration?> FindAsync(ModelProvider provider, string modelId, CancellationToken token);
}

using Microsoft.EntityFrameworkCore;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Infrastructure.Persistence;

namespace YuMes.Infrastructure.Repositories;

internal sealed class ModelConfigurationRepository(YuMesDbContext context)
    : GenericRepository<ModelConfiguration>(context), IModelConfigurationRepository
{
    public async Task<IReadOnlyList<ModelConfiguration>> ListModelsAsync(bool enabledOnly, CancellationToken token) =>
        await context.ModelConfigurations.AsNoTracking()
            .Where(model => !enabledOnly || model.IsEnabled)
            .OrderBy(model => model.DisplayName).ThenBy(model => model.ModelId)
            .ToListAsync(token);

    public Task<ModelConfiguration?> FindAsync(ModelProvider provider, string modelId, CancellationToken token) =>
        context.ModelConfigurations.SingleOrDefaultAsync(model => model.Provider == provider && model.ModelId == modelId, token);
}

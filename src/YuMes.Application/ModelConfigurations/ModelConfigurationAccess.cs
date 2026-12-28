using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.ModelConfigurations;

internal static class ModelConfigurationAccess
{
    internal static async Task<bool> SupportsAsync(
        IModelConfigurationRepository models, string? modelId,
        ModelReasoningEffort? effort, decimal? temperature, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(modelId))
        {
            return false;
        }

        var model = await models.FindAsync(ModelProvider.OpenAI, modelId.Trim(), token);
        return model is { IsEnabled: true } && model.Supports(effort, temperature);
    }
}

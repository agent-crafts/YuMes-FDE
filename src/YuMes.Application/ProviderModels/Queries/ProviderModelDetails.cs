using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Application.ProviderModels.Queries;

public sealed record ProviderModelDetails(
    Guid Id, ModelProvider Provider, string ModelId, string DisplayName,
    ModelReasoningEffort[] Efforts, ModelTemperatureSupport TemperatureSupport, bool IsEnabled, int AgentCount = 0)
{
    internal static ProviderModelDetails From(ProviderModel model) =>
        new(model.Id, model.Provider, model.ModelId, model.DisplayName,
            model.GetSupportedEfforts(), model.TemperatureSupport, model.IsEnabled);
}


using YuMes.Agentic.Core;
using YuMes.Domain.Enums;

namespace YuMes.Application.Agents.Helpers;

internal static class ModelReasoningMapping
{
    internal static AgentReasoningEffort? ToRuntime(ModelReasoningEffort? effort) => effort switch
    {
        null => null,
        ModelReasoningEffort.None => AgentReasoningEffort.None,
        ModelReasoningEffort.Low => AgentReasoningEffort.Low,
        ModelReasoningEffort.Medium => AgentReasoningEffort.Medium,
        ModelReasoningEffort.High => AgentReasoningEffort.High,
        ModelReasoningEffort.ExtraHigh => AgentReasoningEffort.ExtraHigh,
        _ => throw new ArgumentOutOfRangeException(nameof(effort))
    };
}

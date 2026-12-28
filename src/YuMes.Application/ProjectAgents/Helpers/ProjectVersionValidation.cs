using YuMes.Domain.Enums;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Entities;

namespace YuMes.Application.ProjectAgents.Helpers;

internal static class ProjectVersionValidation
{
    internal static bool IsValid(string? instructions, string? model, decimal? temperature, ModelReasoningEffort? effort) =>
        ValidText(instructions, AgentVersion.InstructionsLimit) &&
        ValidText(model, AgentVersion.ModelLimit) &&
        !string.Equals(model!.Trim(), AgentVersion.UnconfiguredModel, StringComparison.OrdinalIgnoreCase) &&
        (temperature is null || temperature is >= 0 and <= 1 && decimal.Round(temperature.Value, 2) == temperature) &&
        OpenAIModelSettings.IsValid(model, effort, temperature);

    private static bool ValidText(string? value, int limit) =>
        !string.IsNullOrWhiteSpace(value) && value.Trim().Length <= limit && !value.Contains('\0');
}

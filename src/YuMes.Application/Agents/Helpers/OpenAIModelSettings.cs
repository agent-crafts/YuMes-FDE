using System.Text.RegularExpressions;
using YuMes.Domain.Enums;

namespace YuMes.Application.Agents.Helpers;

/// <summary>Known OpenAI model settings. Unknown deployment names remain configurable.</summary>
public static class OpenAIModelSettings
{
    public sealed record Rule(string Model, ModelReasoningEffort[] Efforts, string Temperature);

    private static readonly ModelReasoningEffort[] Standard =
        [ModelReasoningEffort.Low, ModelReasoningEffort.Medium, ModelReasoningEffort.High];
    private static readonly ModelReasoningEffort[] Extended =
        [ModelReasoningEffort.None, .. Standard, ModelReasoningEffort.ExtraHigh];

    public static IReadOnlyList<Rule> Rules { get; } =
    [
        new("gpt-5", Standard, "unsupported"),
        new("gpt-5-mini", Standard, "unsupported"),
        new("gpt-5-nano", Standard, "unsupported"),
        new("gpt-5.1", [ModelReasoningEffort.None, .. Standard], "none"),
        new("gpt-5.2", Extended, "none"),
        new("gpt-5.4", Extended, "none"),
        new("gpt-4o", [], "always"),
        new("gpt-4o-mini", [], "always"),
        new("gpt-4.1", [], "always"),
        new("gpt-4.1-mini", [], "always"),
        new("gpt-4.1-nano", [], "always")
    ];

    public static Rule? Find(string? model)
    {
        var name = model?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        return Rules.FirstOrDefault(rule =>
            string.Equals(name, rule.Model, StringComparison.OrdinalIgnoreCase) ||
            Regex.IsMatch(name, "^" + Regex.Escape(rule.Model) + @"-\d{4}-\d{2}-\d{2}$",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
    }

    public static bool SupportsEffort(Rule rule, ModelReasoningEffort? effort) =>
        effort is null || rule.Efforts.Contains(effort.Value);

    public static bool SupportsTemperature(Rule rule, ModelReasoningEffort? effort) =>
        rule.Temperature == "always" ||
        rule.Temperature == "none" && effort == ModelReasoningEffort.None;

    public static bool IsValid(string? model, ModelReasoningEffort? effort, decimal? temperature)
    {
        if (effort is not null && !Enum.IsDefined(effort.Value))
        {
            return false;
        }

        var rule = Find(model);
        return rule is null || SupportsEffort(rule, effort) &&
            (temperature is null || SupportsTemperature(rule, effort));
    }
}

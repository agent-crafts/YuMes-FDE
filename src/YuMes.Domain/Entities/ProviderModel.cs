using YuMes.Domain.Consts;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Entities;

/// <summary>A workspace-approved model available for new agent version configurations.</summary>
public sealed class ProviderModel : Base
{
    public const int NameLimit = 100;

    private ProviderModel(ModelProvider provider, string modelId, string displayName,
        int supportedEfforts, ModelTemperatureSupport temperatureSupport, bool isEnabled)
    {
        Provider = provider;
        ModelId = modelId;
        DisplayName = displayName;
        SupportedEfforts = supportedEfforts;
        TemperatureSupport = temperatureSupport;
        IsEnabled = isEnabled;
    }

    public ModelProvider Provider { get; private set; }
    public string ModelId { get; private set; }
    public string DisplayName { get; private set; }
    public int SupportedEfforts { get; private set; }
    public ModelTemperatureSupport TemperatureSupport { get; private set; }
    public bool IsEnabled { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static ProviderModel Create(
        ModelProvider provider, string modelId, string displayName,
        IReadOnlyCollection<ModelReasoningEffort> efforts, ModelTemperatureSupport temperatureSupport, bool isEnabled)
    {
        if (!Enum.IsDefined(provider))
        {
            throw new ArgumentOutOfRangeException(nameof(provider));
        }

        var identifier = Agent.ValidateText(modelId, AgentVersion.ModelLimit, nameof(modelId));
        if (identifier.Any(char.IsControl) ||
            string.Equals(identifier, AgentVersion.UnconfiguredModel, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(ProviderModelMessages.EnterValidModelIdentifier, nameof(modelId));
        }

        var settings = ValidateSettings(displayName, efforts, temperatureSupport);
        return new(provider, identifier, settings.Name, settings.Efforts, temperatureSupport, isEnabled);
    }

    public void Update(string displayName, IReadOnlyCollection<ModelReasoningEffort> efforts,
        ModelTemperatureSupport temperatureSupport, bool isEnabled)
    {
        EnsureActive();
        var settings = ValidateSettings(displayName, efforts, temperatureSupport);
        DisplayName = settings.Name;
        SupportedEfforts = settings.Efforts;
        TemperatureSupport = temperatureSupport;
        IsEnabled = isEnabled;
        MarkUpdated();
    }

    public void SetEnabled(bool isEnabled)
    {
        EnsureActive();
        if (IsEnabled == isEnabled)
        {
            return;
        }

        IsEnabled = isEnabled;
        MarkUpdated();
    }

    public void SoftDelete()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        MarkUpdated();
    }

    public bool Supports(ModelReasoningEffort? effort, decimal? temperature)
    {
        if (effort is { } value &&
            (!Enum.IsDefined(value) || (SupportedEfforts & (1 << (int)value)) == 0))
        {
            return false;
        }

        if (temperature is null)
        {
            return true;
        }

        return temperature is >= 0 and <= 1 && decimal.Round(temperature.Value, 2) == temperature &&
            (TemperatureSupport == ModelTemperatureSupport.Always ||
             TemperatureSupport == ModelTemperatureSupport.WhenReasoningNone && effort == ModelReasoningEffort.None);
    }

    public ModelReasoningEffort[] GetSupportedEfforts() =>
        Enum.GetValues<ModelReasoningEffort>()
            .Where(effort => (SupportedEfforts & (1 << (int)effort)) != 0)
            .ToArray();

    private void EnsureActive()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(ProviderModelMessages.InactiveModelUpdated);
        }
    }

    private static (string Name, int Efforts) ValidateSettings(
        string displayName, IReadOnlyCollection<ModelReasoningEffort> efforts,
        ModelTemperatureSupport temperatureSupport)
    {
        if (!Enum.IsDefined(temperatureSupport) || efforts.Any(effort => !Enum.IsDefined(effort)))
        {
            throw new ArgumentException(ProviderModelMessages.InvalidModelCapabilities);
        }

        var mask = efforts.Aggregate(0, (current, effort) => current | (1 << (int)effort));
        if (temperatureSupport == ModelTemperatureSupport.WhenReasoningNone &&
            (mask & (1 << (int)ModelReasoningEffort.None)) == 0)
        {
            throw new ArgumentException(ProviderModelMessages.TemperatureRequiresNoneReasoningEffort);
        }

        return (Agent.ValidateText(displayName, NameLimit, nameof(displayName)), mask);
    }
}

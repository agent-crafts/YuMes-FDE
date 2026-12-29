using YuMes.Domain.Consts;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Entities;

public sealed class ProjectAgentVersion : Base
{
    // EF binds this constructor when materializing existing versions, including migrated drafts.
    private ProjectAgentVersion(
        Guid projectAgentId,
        Guid? sourceCatalogVersionId,
        int versionNumber,
        string instructions,
        string model,
        decimal? temperature,
        AgentVersionStatus status)
    {
        ProjectAgentId = projectAgentId;
        SourceCatalogVersionId = sourceCatalogVersionId;
        VersionNumber = versionNumber;
        Instructions = instructions;
        Model = model;
        Temperature = temperature;
        Status = status;
    }

    internal static ProjectAgentVersion Create(
        Guid projectAgentId,
        Guid? sourceCatalogVersionId,
        int versionNumber,
        string instructions,
        string model,
        decimal? temperature,
        ModelReasoningEffort? reasoningEffort = null) =>
        new ProjectAgentVersion(
            projectAgentId,
            sourceCatalogVersionId,
            versionNumber,
            Agent.ValidateText(instructions, AgentVersion.InstructionsLimit, nameof(instructions)),
            ValidateModel(model),
            ValidateTemperature(temperature),
            AgentVersionStatus.Draft) { ReasoningEffort = AgentVersion.ValidateReasoningEffort(reasoningEffort) };

    public Guid ProjectAgentId { get; private set; }
    public Guid? SourceCatalogVersionId { get; private set; }
    public int VersionNumber { get; private set; }
    public AgentVersionStatus Status { get; private set; }
    public string Instructions { get; private set; }
    public string Model { get; private set; }
    public decimal? Temperature { get; private set; }
    public ModelReasoningEffort? ReasoningEffort { get; private set; }
    public DateTimeOffset? ActivatedAtUtc { get; private set; }
    public bool HasConfiguredModel =>
        !string.IsNullOrWhiteSpace(Model) &&
        !string.Equals(Model, AgentVersion.UnconfiguredModel, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// True when this version is the active, configured version of the same assignment and is newer than
    /// <paramref name="version"/>, so a conversation pinned to <paramref name="version"/> may offer an upgrade.
    /// </summary>
    public bool CanUpgradeFrom(ProjectAgentVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);

        return Status == AgentVersionStatus.Active
            && HasConfiguredModel
            && !string.IsNullOrWhiteSpace(Instructions)
            && ProjectAgentId == version.ProjectAgentId
            && VersionNumber > version.VersionNumber;
    }

    internal void UpdateDraft(
        string instructions, string model, decimal? temperature, ModelReasoningEffort? reasoningEffort = null)
    {
        if (Status != AgentVersionStatus.Draft)
        {
            throw new InvalidOperationException(AgentVersionMessages.DraftRequired);
        }

        var newInstructions = Agent.ValidateText(instructions, AgentVersion.InstructionsLimit, nameof(instructions));
        var newModel = ValidateModel(model);
        var newTemperature = ValidateTemperature(temperature);
        var newEffort = AgentVersion.ValidateReasoningEffort(reasoningEffort);
        Instructions = newInstructions;
        Model = newModel;
        Temperature = newTemperature;
        ReasoningEffort = newEffort;
        MarkUpdated();
    }

    internal void Activate()
    {
        Status = AgentVersionStatus.Active;
        MarkUpdated();
        ActivatedAtUtc ??= UpdatedAtUtc;
    }

    internal void Archive()
    {
        Status = AgentVersionStatus.Archived;
        MarkUpdated();
    }

    private static string ValidateModel(string model)
    {
        var value = Agent.ValidateText(model, AgentVersion.ModelLimit, nameof(model));

        if (value.Any(char.IsControl))
        {
            throw new ArgumentException(AgentVersionMessages.ModelControlCharacters, nameof(model));
        }

        return !string.Equals(value, AgentVersion.UnconfiguredModel, StringComparison.OrdinalIgnoreCase) ? value
            : throw new ArgumentException(AgentVersionMessages.ModelRequired, nameof(model));
    }

    private static decimal? ValidateTemperature(decimal? value)
    {
        if (value is null || value is >= 0 and <= 1 && decimal.Round(value.Value, 2) == value)
        {
            return value;
        }

        throw new ArgumentOutOfRangeException(nameof(value), AgentVersionMessages.TemperatureRange);
    }
}

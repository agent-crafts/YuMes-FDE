using YuMes.Domain.Consts;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Entities;

/// <summary>Availability of a catalog agent within one project.</summary>
public sealed class ProjectAgent : Base
{
    private readonly List<ProjectAgentVersion> versions = [];

    public IReadOnlyCollection<ProjectAgentVersion> Versions => versions.AsReadOnly();

    private ProjectAgent(Guid projectId, Guid agentId)
    {
        ProjectId = projectId != Guid.Empty ? projectId : throw new ArgumentException(ProjectMessages.Required);
        AgentId = agentId != Guid.Empty ? agentId : throw new ArgumentException("Agent is required.");
    }

    public Guid ProjectId { get; private set; }
    public Guid AgentId { get; private set; }
    public AgentStatus Status { get; private set; } = AgentStatus.Disabled;

    public static ProjectAgent Create(Guid projectId, Guid agentId) => new(projectId, agentId);

    public ProjectAgentVersion InitializeVersion(AgentVersion source)
    {
        if (versions.Count != 0)
        {
            throw new InvalidOperationException("Project versions already exist.");
        }

        if (source.AgentId != AgentId || source.Status != AgentVersionStatus.Active || !source.HasConfiguredModel)
        {
            throw new ArgumentException("An active version of the assigned catalog agent is required.", nameof(source));
        }

        var version = ProjectAgentVersion.Create(Id, source.Id, 1, source.Instructions, source.Model, source.Temperature, source.ReasoningEffort);
        versions.Add(version);
        version.Activate();
        MarkUpdated();
        return version;
    }

    public ProjectAgentVersion AddDraft(string instructions, string model, decimal? temperature,
        ModelReasoningEffort? reasoningEffort = null)
    {
        if (versions.Count == 0)
        {
            throw new InvalidOperationException("Initialize the project version first.");
        }

        var number = checked(versions.Max(v => v.VersionNumber) + 1);
        var version = ProjectAgentVersion.Create(Id, null, number, instructions, model, temperature, reasoningEffort);
        versions.Add(version);
        MarkUpdated();
        return version;
    }

    public void UpdateDraft(
        ProjectAgentVersion version,
        string instructions,
        string model,
        decimal? temperature,
        ModelReasoningEffort? reasoningEffort = null)
    {
        if (!versions.Contains(version))
        {
            throw new ArgumentException("Version does not belong to this project agent.", nameof(version));
        }

        version.UpdateDraft(instructions, model, temperature, reasoningEffort);
        MarkUpdated();
    }

    public void Activate(ProjectAgentVersion version)
    {
        if (!versions.Contains(version)
            || version.Status is not (AgentVersionStatus.Draft or AgentVersionStatus.Archived)
            || !version.HasConfiguredModel)
        {
            throw new InvalidOperationException("Only a configured draft or archived version of this project agent can be activated.");
        }

        versions.SingleOrDefault(v => v.Status == AgentVersionStatus.Active)?.Archive();
        version.Activate();
        MarkUpdated();
    }

    public void Enable() => SetStatus(AgentStatus.Active);

    public void Disable() => SetStatus(AgentStatus.Disabled);

    private void SetStatus(AgentStatus status)
    {
        if (Status == status)
        {
            return;
        }
        Status = status;
        MarkUpdated();
    }
}

using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Tests.Entities;

public sealed class AgentModelSettingsTests
{
    [Fact]
    public void Provider_defaults_and_effort_are_copied_to_project_versions()
    {
        var agent = Agent.Create("Analyst", null, Guid.NewGuid());
        var catalog = agent.AddDraft("Instructions", "gpt-5.2", null, ModelReasoningEffort.High);
        agent.Activate(catalog);
        var project = ProjectAgent.Create(Guid.NewGuid(), agent.Id);

        var version = project.InitializeVersion(catalog);

        Assert.Null(version.Temperature);
        Assert.Equal(ModelReasoningEffort.High, version.ReasoningEffort);
        Assert.Equal(catalog.Id, version.SourceCatalogVersionId);
    }

    [Fact]
    public void Draft_can_clear_temperature_and_effort()
    {
        var agent = Agent.Create("Analyst", null, Guid.NewGuid());
        var draft = agent.AddDraft("Instructions", "model", 0.2m, ModelReasoningEffort.Low);

        agent.UpdateDraft(draft, "Updated", "model", null);

        Assert.Null(draft.Temperature);
        Assert.Null(draft.ReasoningEffort);
    }

    [Fact]
    public void Invalid_effort_is_rejected()
    {
        var agent = Agent.Create("Analyst", null, Guid.NewGuid());

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            agent.AddDraft("Instructions", "model", null, (ModelReasoningEffort)99));
    }
}

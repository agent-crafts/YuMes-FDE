using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Tests.Entities;

public sealed class ModelConfigurationTests
{
    [Fact]
    public void Supports_only_configured_efforts_and_temperature_modes()
    {
        var model = ModelConfiguration.Create(ModelProvider.OpenAI, "gpt-5.2", "GPT 5.2",
            [ModelReasoningEffort.None, ModelReasoningEffort.High],
            ModelTemperatureSupport.WhenReasoningNone, true);

        Assert.True(model.Supports(null, null));
        Assert.True(model.Supports(ModelReasoningEffort.None, 0.2m));
        Assert.True(model.Supports(ModelReasoningEffort.High, null));
        Assert.False(model.Supports(ModelReasoningEffort.High, 0.2m));
        Assert.False(model.Supports(ModelReasoningEffort.Low, null));
        Assert.False(model.Supports(null, 1.1m));
        Assert.False(model.Supports(ModelReasoningEffort.None, 0.123m));
    }

    [Fact]
    public void Soft_delete_is_idempotent_and_prevents_updates()
    {
        var model = ModelConfiguration.Create(
            ModelProvider.OpenAI, "model", "Model", [], ModelTemperatureSupport.Always, true);

        model.SoftDelete();
        var updatedAt = model.UpdatedAtUtc;
        model.SoftDelete();

        Assert.False(model.IsActive);
        Assert.NotNull(updatedAt);
        Assert.Equal(updatedAt, model.UpdatedAtUtc);
        Assert.Throws<InvalidOperationException>(() => model.SetEnabled(false));
        Assert.Throws<InvalidOperationException>(() =>
            model.Update("Updated", [], ModelTemperatureSupport.Always, true));
    }

    [Fact]
    public void Temperature_with_none_requires_none_to_be_configured()
    {
        Assert.Throws<ArgumentException>(() => ModelConfiguration.Create(
            ModelProvider.OpenAI, "model", "Model", [ModelReasoningEffort.High],
            ModelTemperatureSupport.WhenReasoningNone, true));
    }
}

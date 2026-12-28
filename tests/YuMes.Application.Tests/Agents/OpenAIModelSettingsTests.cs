using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Enums;

namespace YuMes.Application.Tests.Agents;

public sealed class OpenAIModelSettingsTests
{
    [Theory]
    [InlineData("gpt-5", null, null, true)]
    [InlineData("gpt-5", ModelReasoningEffort.High, 0.2, false)]
    [InlineData("gpt-5.2", ModelReasoningEffort.None, 0.2, true)]
    [InlineData("gpt-5.2-2025-12-11", ModelReasoningEffort.High, 0.2, false)]
    [InlineData("gpt-4.1", null, 0.2, true)]
    [InlineData("gpt-4.1", ModelReasoningEffort.High, null, false)]
    [InlineData("custom-deployment", ModelReasoningEffort.High, null, true)]
    public void Validates_known_models(
        string model, ModelReasoningEffort? effort, double? temperature, bool expected)
    {
        Assert.Equal(expected, OpenAIModelSettings.IsValid(model, effort, (decimal?)temperature));
    }
}

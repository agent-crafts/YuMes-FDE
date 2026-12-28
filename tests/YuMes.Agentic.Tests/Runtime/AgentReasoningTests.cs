using Microsoft.Extensions.AI;
using YuMes.Agentic.Core;

namespace YuMes.Agentic.Tests.Runtime;

public sealed class AgentReasoningTests
{
    [Fact]
    public void Default_effort_does_not_set_reasoning_options()
    {
        Assert.Null(AgentRunner.CreateReasoningOptions(null));
    }

    [Theory]
    [InlineData(AgentReasoningEffort.None, ReasoningEffort.None)]
    [InlineData(AgentReasoningEffort.Low, ReasoningEffort.Low)]
    [InlineData(AgentReasoningEffort.Medium, ReasoningEffort.Medium)]
    [InlineData(AgentReasoningEffort.High, ReasoningEffort.High)]
    [InlineData(AgentReasoningEffort.ExtraHigh, ReasoningEffort.ExtraHigh)]
    public void Maps_requested_effort(AgentReasoningEffort effort, ReasoningEffort expected)
    {
        Assert.Equal(expected, AgentRunner.CreateReasoningOptions(effort)!.Effort);
    }
}

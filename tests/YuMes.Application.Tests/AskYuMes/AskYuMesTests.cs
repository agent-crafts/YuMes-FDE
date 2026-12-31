using YuMes.Agentic.Core;
using YuMes.Application.AskYuMes.Commands;

namespace YuMes.Application.Tests.AskYuMes;

public sealed class AskYuMesTests
{
    [Fact]
    public async Task Answers_with_the_readme_and_without_tools()
    {
        var runner = new CapturingRunner();
        var handler = new AskYuMesHandler(runner);
        using var cancellation = new CancellationTokenSource();
        var history = new[] { new AgentConversationTurn("What is YuMes?", "A workspace.") };

        var answer = await handler.Handle(new AskYuMesCommand("How do I use it?", history), cancellation.Token);

        Assert.NotNull(answer);
        Assert.Equal("Guidance", answer.Intro);
        Assert.Single(answer.Steps);
        Assert.Single(answer.Suggestions);
        var request = Assert.IsType<AgentRunRequest>(runner.Request);
        Assert.Contains("# YuMes ASI", request.Agent.Instructions);
        Assert.Equal(history, request.History);
        Assert.Null(request.Tools);
        Assert.Equal(cancellation.Token, runner.Token);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Rejects_empty_questions_before_running(string question)
    {
        var runner = new CapturingRunner();
        var answer = await new AskYuMesHandler(runner).Handle(new AskYuMesCommand(question, null), default);

        Assert.Null(answer);
        Assert.Null(runner.Request);
    }

    [Fact]
    public async Task Rejects_oversized_history_before_running()
    {
        var runner = new CapturingRunner();
        var history = new[] { new AgentConversationTurn("Question", new string('x', 4001)) };

        var answer = await new AskYuMesHandler(runner).Handle(new AskYuMesCommand("Question", history), default);

        Assert.Null(answer);
        Assert.Null(runner.Request);
    }

    private sealed class CapturingRunner : IAgentRunner
    {
        public AgentRunRequest? Request { get; private set; }
        public CancellationToken Token { get; private set; }

        public Task<AgentRunResponse> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
        {
            Request = request;
            Token = cancellationToken;
            return Task.FromResult(new AgentRunResponse("""{"intro":"Guidance","steps":["Open Agents"],"closing":"","suggestions":["What next?"]}"""));
        }

        public Task<AgentRunResponse<T>> RunAsync<T>(
            AgentRunRequest request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}

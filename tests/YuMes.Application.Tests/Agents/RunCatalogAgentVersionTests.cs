using YuMes.Agentic.Core;
using YuMes.Application.Agents.Commands;
using YuMes.Application.Agents.Enums;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.Agents;

public sealed class RunCatalogAgentVersionTests
{
    [Fact]
    public async Task Owner_tests_the_selected_draft_without_a_project_or_tools()
    {
        var agent = Agent.Create("Analyst", null, Guid.NewGuid());
        var active = agent.AddDraft("Published instructions", "published-model", 0.2m);
        agent.Activate(active);
        var draft = agent.AddDraft("Draft instructions", "draft-model", 0.4m);
        var runtime = new RecordingRuntime();
        var handler = CreateHandler(User.CreateOwner("owner", "owner@example.com"), agent, runtime);

        var result = await handler.Handle(
            new RunCatalogAgentVersionCommand(agent.Id, draft.Id, "Hello", [], null), CancellationToken.None);

        Assert.Equal(PlaygroundResultStatus.Completed, result.Status);
        Assert.Equal(draft.Id, result.ActiveVersionId);
        var request = Assert.IsType<AgentRunRequest>(runtime.Request);
        Assert.StartsWith("Draft instructions", request.Agent.Instructions);
        Assert.Equal("draft-model", request.Agent.Model);
        Assert.Equal(0.4f, request.Agent.Temperature);
        Assert.Null(request.Tools);
        Assert.Null(request.Context);
        Assert.Equal(AgentVersionStatus.Draft, draft.Status);
        Assert.Equal(AgentVersionStatus.Active, active.Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Non_owner_cannot_run_a_catalog_draft(bool inactive)
    {
        var user = User.CreateMember("member", "member@example.com");
        if (inactive)
        {
            user.Deactivate();
        }

        var agent = Agent.Create("Analyst", null, Guid.NewGuid());
        var draft = agent.AddDraft("Instructions", "model", 0.2m);
        var runtime = new RecordingRuntime();
        var handler = CreateHandler(user, agent, runtime);

        var result = await handler.Handle(
            new RunCatalogAgentVersionCommand(agent.Id, draft.Id, "Hello", [], null), CancellationToken.None);

        Assert.Equal(PlaygroundResultStatus.Unavailable, result.Status);
        Assert.Null(runtime.Request);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Owner_tests_active_or_archived_version_without_changing_status(bool archived)
    {
        var agent = Agent.Create("Analyst", null, Guid.NewGuid());
        var version = agent.AddDraft("Original instructions", "original-model", 0.2m);
        agent.Activate(version);
        if (archived)
        {
            var next = agent.AddDraft("New instructions", "new-model", 0.4m);
            agent.Activate(next);
        }

        var runtime = new RecordingRuntime();
        var handler = CreateHandler(User.CreateOwner("owner", "owner@example.com"), agent, runtime);
        var result = await handler.Handle(new RunCatalogAgentVersionCommand(
            agent.Id, version.Id, "Hello", [], null), CancellationToken.None);

        Assert.Equal(PlaygroundResultStatus.Completed, result.Status);
        Assert.Equal(version.Id, result.ActiveVersionId);
        var request = Assert.IsType<AgentRunRequest>(runtime.Request);
        Assert.StartsWith("Original instructions", request.Agent.Instructions);
        Assert.Equal("original-model", request.Agent.Model);
        Assert.Null(request.Tools);
        Assert.Null(request.Context);
        Assert.Equal(archived ? AgentVersionStatus.Archived : AgentVersionStatus.Active, version.Status);
    }

    [Fact]
    public async Task Unrelated_version_cannot_be_tested()
    {
        var agent = Agent.Create("Analyst", null, Guid.NewGuid());
        var runtime = new RecordingRuntime();
        var handler = CreateHandler(User.CreateOwner("owner", "owner@example.com"), agent, runtime);

        var result = await handler.Handle(new RunCatalogAgentVersionCommand(
            agent.Id, Guid.NewGuid(), "Hello", [], null), CancellationToken.None);

        Assert.Equal(PlaygroundResultStatus.Unavailable, result.Status);
        Assert.Null(runtime.Request);
    }

    [Fact]
    public async Task History_from_another_version_is_rejected()
    {
        var agent = Agent.Create("Analyst", null, Guid.NewGuid());
        var draft = agent.AddDraft("Instructions", "model", 0.2m);
        var runtime = new RecordingRuntime();
        var handler = CreateHandler(User.CreateOwner("owner", "owner@example.com"), agent, runtime);

        var result = await handler.Handle(new RunCatalogAgentVersionCommand(
            agent.Id, draft.Id, "Next", [new AgentConversationTurn("Hello", "Hi")], Guid.NewGuid()),
            CancellationToken.None);

        Assert.Equal(PlaygroundResultStatus.VersionChanged, result.Status);
        Assert.Null(runtime.Request);
    }

    private static RunCatalogAgentVersionHandler CreateHandler(User user, Agent agent, RecordingRuntime runtime)
    {
        var application = TestProxy<IApplicationContext>.Create((method, _) =>
            method.Name == "get_UserId" ? user.Id : throw new NotSupportedException(method.Name));
        var users = TestProxy<IUserRepository>.Create((method, _) =>
            method.Name == nameof(IUserRepository.GetByIdAsync)
                ? Task.FromResult<User?>(user) : throw new NotSupportedException(method.Name));
        var agents = TestProxy<IAgentRepository>.Create((method, _) =>
            method.Name == nameof(IAgentRepository.GetByIdAsync)
                ? Task.FromResult<Agent?>(agent) : throw new NotSupportedException(method.Name));

        return new(application, users, agents, runtime);
    }

    private sealed class RecordingRuntime : IAgentRunner
    {
        public AgentRunRequest? Request { get; private set; }

        public Task<AgentRunResponse> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
        {
            Request = request;
            return Task.FromResult(new AgentRunResponse("Response"));
        }

        public Task<AgentRunResponse<T>> RunAsync<T>(
            AgentRunRequest request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}

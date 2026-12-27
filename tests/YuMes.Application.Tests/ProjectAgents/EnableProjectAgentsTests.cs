using YuMes.Application.ProjectAgents.Commands;
using YuMes.Application.Projects.Helpers;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.Agents;

public sealed class EnableProjectAgentsTests
{
    [Fact]
    public async Task Empty_selection_is_rejected_before_access()
    {
        var handler = new EnableProjectAgentsHandler(null!, null!, null!, null!);
        Assert.Equal(AgentSaveResult.InvalidTransition,
            await handler.Handle(new(Guid.NewGuid(), []), default));
        Assert.Equal(AgentSaveResult.InvalidTransition,
            await handler.Handle(new(Guid.NewGuid(), [Guid.Empty]), default));
    }

    [Fact]
    public async Task Unauthorized_project_does_not_load_agents()
    {
        var context = new Context(null);
        var access = new ProjectManagementAccess(context, null!, null!);
        var handler = new EnableProjectAgentsHandler(access, null!, null!, new Work());
        Assert.Equal(AgentSaveResult.NotFound,
            await handler.Handle(new(Guid.NewGuid(), [Guid.NewGuid()]), default));
    }

    [Fact]
    public async Task Enables_and_initializes_selected_agent()
    {
        var owner = User.CreateOwner("owner", "owner@example.com");
        var project = Project.Create("Project");
        var agent = Agent.Create("Agent", null, Guid.NewGuid());
        var version = agent.AddDraft("Instructions", "model", 0.2m);
        agent.Activate(version);
        var users = TestProxy<IUserRepository>.Create((_, _) => Task.FromResult<User?>(owner));
        var projects = TestProxy<IProjectRepository>.Create((_, _) => Task.FromResult<Project?>(project));
        var agents = TestProxy<IAgentRepository>.Create((_, _) => Task.FromResult<Agent?>(agent));
        ProjectAgent? added = null;
        var assignments = TestProxy<IProjectAgentRepository>.Create((method, args) =>
        {
            if (method.Name == nameof(IProjectAgentRepository.GetTrackedAsync))
                return Task.FromResult<ProjectAgent?>(null);
            if (method.Name == nameof(IProjectAgentRepository.Add))
            {
                added = (ProjectAgent)args![0]!;
                return null;
            }
            throw new NotSupportedException(method.Name);
        });
        var handler = new EnableProjectAgentsHandler(
            new ProjectManagementAccess(new Context(owner.Id), projects, users), agents, assignments, new Work());
        Assert.Equal(AgentSaveResult.Saved,
            await handler.Handle(new(project.Id, [agent.Id, agent.Id]), default));
        Assert.NotNull(added);
        Assert.Equal(project.Id, added.ProjectId);
        Assert.Equal(agent.Id, added.AgentId);
        Assert.Equal(AgentStatus.Active, added.Status);
        Assert.Single(added.Versions);
    }

    private sealed class Context(Guid? userId) : IApplicationContext
    {
        public Guid? UserId => userId;
        public Guid? ProjectId => null;
    }

    private sealed class Work : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken token = default) => Task.FromResult(1);
        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation, Func<TResult, bool> succeeded,
            Func<PersistenceFailure, TResult> onFailure, CancellationToken token = default) => operation(token);
    }
}

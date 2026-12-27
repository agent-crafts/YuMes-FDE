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
        var handler = new EnableProjectAgentsHandler(null!, null!, null!, null!, null!, null!);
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
        var handler = new EnableProjectAgentsHandler(access, null!, null!, null!, null!, new Work());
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
        var tool = Tool.Create("test_tool", "Test tool", "Description", ToolType.Native);
        tool.GrantPermission(agent.Id);
        var otherTool = Tool.Create("other_tool", "Other tool", "Description", ToolType.Native);
        otherTool.GrantPermission(Guid.NewGuid());
        var tools = TestProxy<IToolRepository>.Create((method, _) =>
        {
            Assert.Equal(nameof(IToolRepository.ListAsync), method.Name);
            return Task.FromResult<IReadOnlyList<Tool>>([tool, otherTool]);
        });
        ProjectAgentTool? addedTool = null;
        var toolAssignments = TestProxy<IProjectAgentToolRepository>.Create((method, args) =>
        {
            if (method.Name == nameof(IProjectAgentToolRepository.GetTrackedAsync))
                return Task.FromResult<ProjectAgentTool?>(null);
            if (method.Name == nameof(IProjectAgentToolRepository.Add))
            {
                addedTool = (ProjectAgentTool)args![0]!;
                return null;
            }
            throw new NotSupportedException(method.Name);
        });

        var handler = new EnableProjectAgentsHandler(
            new ProjectManagementAccess(new Context(owner.Id), projects, users),
            agents, assignments, tools, toolAssignments, new Work());
        Assert.Equal(AgentSaveResult.Saved,
            await handler.Handle(new(project.Id, [agent.Id, agent.Id]), default));
        Assert.NotNull(added);
        Assert.Equal(project.Id, added.ProjectId);
        Assert.Equal(agent.Id, added.AgentId);
        Assert.Equal(AgentStatus.Active, added.Status);
        Assert.Single(added.Versions);
        Assert.NotNull(addedTool);
        Assert.Equal(added.Id, addedTool.ProjectAgentId);
        Assert.Equal(tool.Id, addedTool.ToolId);
        Assert.Equal(ToolStatus.Active, addedTool.Status);
    }

    [Fact]
    public async Task Reenabling_preserves_existing_tool_settings()
    {
        var owner = User.CreateOwner("owner", "owner@example.com");
        var project = Project.Create("Project");
        var agent = Agent.Create("Agent", null, Guid.NewGuid());
        agent.Activate(agent.AddDraft("Instructions", "model", 0.2m));
        var assignment = ProjectAgent.Create(project.Id, agent.Id);
        assignment.InitializeVersion(agent.Versions.Single(v => v.Status == AgentVersionStatus.Active));
        assignment.Disable();

        var users = TestProxy<IUserRepository>.Create((_, _) => Task.FromResult<User?>(owner));
        var projects = TestProxy<IProjectRepository>.Create((_, _) => Task.FromResult<Project?>(project));
        var agents = TestProxy<IAgentRepository>.Create((_, _) => Task.FromResult<Agent?>(agent));
        var assignments = TestProxy<IProjectAgentRepository>.Create((_, _) => Task.FromResult<ProjectAgent?>(assignment));
        var handler = new EnableProjectAgentsHandler(
            new ProjectManagementAccess(new Context(owner.Id), projects, users),
            agents, assignments, null!, null!, new Work());

        Assert.Equal(AgentSaveResult.Saved, await handler.Handle(new(project.Id, [agent.Id]), default));
        Assert.Equal(AgentStatus.Active, assignment.Status);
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

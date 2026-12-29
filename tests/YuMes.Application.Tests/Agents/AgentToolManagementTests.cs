using YuMes.Application.Agents.Commands;
using YuMes.Application.Agents.Queries;
using YuMes.Application.ProjectAgentTools.Commands;
using YuMes.Application.Projects.Helpers;
using YuMes.Application.Tools.Commands;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.Agents;

public sealed class AgentToolManagementTests
{
    [Theory]
    [InlineData(true, false, true, "Search", ToolManagementResult.Saved)]
    [InlineData(false, false, true, "Search", ToolManagementResult.ProjectChanged)]
    [InlineData(true, true, true, "Search", ToolManagementResult.ProjectChanged)]
    [InlineData(true, false, false, "Search", ToolManagementResult.AgentToolNotFound)]
    [InlineData(true, false, true, "search", ToolManagementResult.ConfirmationMismatch)]
    public async Task Agent_status_changes_require_current_project_access_and_assignment(
        bool manager, bool stale, bool assigned, string confirmation, ToolManagementResult expected)
    {
        var fixture = new Fixture(owner: false, manager);
        if (assigned)
        {
            var assignment = ProjectAgentTool.Create(fixture.ProjectAgent.Id, fixture.Tool.Id);
            fixture.Availability.Add(assignment);
        }

        var result = await fixture.Status.Handle(
            new(stale ? fixture.OtherProjectAgent.ProjectId : fixture.Project.Id, fixture.Agent.Id, fixture.Tool.Id, ToolManagementAction.Enable,
                confirmation), default);

        Assert.Equal(expected, result);
        if (expected == ToolManagementResult.Saved)
        {
            var availability = Assert.Single(fixture.Availability);
            Assert.Equal(fixture.ProjectAgent.Id, availability.ProjectAgentId);
            Assert.Equal(ToolStatus.Active, availability.Status);
            Assert.Equal(fixture.Tool.Id, availability.ToolId);
            Assert.Equal(1, fixture.Work.Saves);
        }
        else
        {
            Assert.Equal(assigned ? 1 : 0, fixture.Availability.Count);
            Assert.Equal(0, fixture.Work.Saves);
        }

        Assert.False(fixture.Tool.IsAllowed(fixture.Agent.Id));
    }

    [Theory]
    [InlineData(true, true, "Search", SetToolPermissionsResult.Saved)]
    [InlineData(false, true, "Search", SetToolPermissionsResult.NotFound)]
    [InlineData(true, false, "Search", SetToolPermissionsResult.NotFound)]
    [InlineData(true, true, "search", SetToolPermissionsResult.Invalid)]
    public async Task Removing_an_assignment_requires_an_owner_existing_agent_and_exact_confirmation(
        bool owner, bool existingAgent, string confirmation, SetToolPermissionsResult expected)
    {
        var fixture = new Fixture(owner, manager: true);
        fixture.Tool.GrantPermission(fixture.Agent.Id);

        var result = await fixture.Remove.Handle(
            new(fixture.Tool.Id, existingAgent ? fixture.Agent.Id : Guid.NewGuid(), confirmation), default);

        Assert.Equal(expected, result);
        Assert.Equal(expected != SetToolPermissionsResult.Saved, fixture.Tool.IsAllowed(fixture.Agent.Id));
        Assert.Equal(expected == SetToolPermissionsResult.Saved ? 1 : 0, fixture.Work.Saves);
        Assert.Empty(fixture.Availability);
    }

    [Fact]
    public async Task Enabling_and_disabling_one_project_agent_preserves_other_assignments()
    {
        var fixture = new Fixture(owner: true, manager: true);
        fixture.Tool.GrantPermission(fixture.Agent.Id);
        fixture.Availability.Add(ProjectAgentTool.Create(fixture.ProjectAgent.Id, fixture.Tool.Id));
        var other = ProjectAgentTool.Create(fixture.OtherProjectAgent.Id, fixture.Tool.Id);
        other.Enable();
        fixture.Availability.Add(other);

        Assert.Equal(ToolManagementResult.Saved, await fixture.Status.Handle(
            new(fixture.Project.Id, fixture.Agent.Id, fixture.Tool.Id, ToolManagementAction.Enable, "Search"), default));
        Assert.Equal(ToolManagementResult.Saved, await fixture.Status.Handle(
            new(fixture.Project.Id, fixture.Agent.Id, fixture.Tool.Id, ToolManagementAction.Disable, "Search"), default));

        Assert.Equal(2, fixture.Availability.Count);
        Assert.Equal(ToolStatus.Active, other.Status);
        Assert.Equal(ToolStatus.Disabled, fixture.Availability.Single(
            item => item.ProjectAgentId == fixture.ProjectAgent.Id).Status);
        Assert.True(fixture.Tool.IsAllowed(fixture.Agent.Id));
    }

    [Theory]
    [InlineData(true, false, ToolManagementResult.Saved)]
    [InlineData(false, true, ToolManagementResult.Saved)]
    [InlineData(false, false, ToolManagementResult.ProjectChanged)]
    public async Task Adding_a_project_tool_requires_owner_or_project_manager(
        bool owner, bool manager, ToolManagementResult expected)
    {
        var fixture = new Fixture(owner, manager);

        var result = await fixture.Manage.Handle(new(fixture.Project.Id, fixture.Agent.Id,
            [fixture.Tool.Id], ProjectAgentToolOperation.Add), default);

        Assert.Equal(expected, result);
        Assert.False(fixture.Tool.IsAllowed(fixture.Agent.Id));
        Assert.Equal(expected == ToolManagementResult.Saved ? 1 : 0, fixture.Availability.Count);
    }

    [Theory]
    [InlineData(true, ToolManagementResult.Saved)]
    [InlineData(false, ToolManagementResult.Invalid)]
    public async Task Adding_mcp_tools_checks_project_availability_in_one_batch(
        bool available, ToolManagementResult expected)
    {
        var fixture = new Fixture(owner: false, manager: true, type: ToolType.Mcp, mcpAvailable: available);

        var result = await fixture.Manage.Handle(new(fixture.Project.Id, fixture.Agent.Id,
            [fixture.Tool.Id], ProjectAgentToolOperation.Add), default);

        Assert.Equal(expected, result);
        Assert.Equal(1, fixture.McpBatchReads);
        Assert.Equal(expected == ToolManagementResult.Saved ? 1 : 0, fixture.Availability.Count);
    }

    [Fact]
    public async Task Removing_a_project_tool_does_not_change_other_projects()
    {
        var fixture = new Fixture(owner: false, manager: true);
        var current = ProjectAgentTool.Create(fixture.ProjectAgent.Id, fixture.Tool.Id);
        var other = ProjectAgentTool.Create(fixture.OtherProjectAgent.Id, fixture.Tool.Id);
        fixture.Availability.AddRange([current, other]);

        var result = await fixture.Manage.Handle(new(fixture.Project.Id, fixture.Agent.Id,
            [fixture.Tool.Id], ProjectAgentToolOperation.Remove, "Search"), default);

        Assert.Equal(ToolManagementResult.Saved, result);
        Assert.Same(other, Assert.Single(fixture.Availability));
    }

    [Theory]
    [InlineData(true, true, SetToolPermissionsResult.Saved)]
    [InlineData(false, true, SetToolPermissionsResult.NotFound)]
    [InlineData(true, false, SetToolPermissionsResult.NotFound)]
    public async Task Assigning_catalog_tools_requires_an_active_owner_and_existing_agent(
        bool owner, bool existingAgent, SetToolPermissionsResult expected)
    {
        var fixture = new Fixture(owner, manager: true);

        var result = await fixture.Assign.Handle(
            new(existingAgent ? fixture.Agent.Id : Guid.NewGuid(), [fixture.Tool.Id]), default);

        Assert.Equal(expected, result);
        Assert.Equal(expected == SetToolPermissionsResult.Saved, fixture.Tool.IsAllowed(fixture.Agent.Id));
        Assert.Equal(expected == SetToolPermissionsResult.Saved ? 1 : 0, fixture.Work.Saves);
        Assert.Empty(fixture.Availability);
    }

    [Theory]
    [InlineData(true, "Search", ToolManagementResult.Saved)]
    [InlineData(false, "Search", ToolManagementResult.Forbidden)]
    [InlineData(true, "search", ToolManagementResult.ConfirmationMismatch)]
    public async Task Deleting_a_catalog_tool_requires_owner_and_exact_confirmation(
        bool owner, string confirmation, ToolManagementResult expected)
    {
        var fixture = new Fixture(owner, manager: true);

        var result = await fixture.Delete.Handle(new(fixture.Tool.Id, confirmation), default);

        Assert.Equal(expected, result);
        Assert.Equal(expected != ToolManagementResult.Saved, fixture.Tool.IsActive);
        Assert.Equal(expected == ToolManagementResult.Saved ? 1 : 0, fixture.Work.Saves);
    }

    [Fact]
    public async Task A_tool_assigned_to_an_agent_cannot_be_deleted()
    {
        var fixture = new Fixture(owner: true, manager: true);
        fixture.Tool.GrantPermission(fixture.Agent.Id);

        var result = await fixture.Delete.Handle(new(fixture.Tool.Id, fixture.Tool.DisplayName), default);

        Assert.Equal(ToolManagementResult.InUse, result);
        Assert.True(fixture.Tool.IsActive);
        Assert.Equal(0, fixture.Work.Saves);
    }

    [Fact]
    public async Task Missing_project_agent_activation_is_disabled()
    {
        var fixture = new Fixture(owner: true, manager: true);
        fixture.Tool.GrantPermission(fixture.Agent.Id);

        var result = await fixture.List.Handle(new(fixture.Agent.Id, fixture.Project.Id), default);

        Assert.Empty(result);
        Assert.Empty(fixture.Availability);
    }

    private sealed class Fixture
    {
        public Project Project { get; } = Project.Create("Project");
        public Agent Agent { get; } = Agent.Create("Agent", null, Guid.NewGuid());
        public ProjectAgent ProjectAgent { get; }
        public ProjectAgent OtherProjectAgent { get; }
        public Tool Tool { get; }
        public int McpBatchReads { get; private set; }
        public List<ProjectAgentTool> Availability { get; } = [];
        public TestWork Work { get; } = new();
        public ManageProjectAgentToolHandler Manage { get; }
        public SetProjectAgentToolStatusHandler Status { get; }
        public RemoveToolAgentHandler Remove { get; }
        public AssignAgentToolsHandler Assign { get; }
        public DeleteToolHandler Delete { get; }
        public GetAgentToolsHandler List { get; }

        public Fixture(bool owner, bool manager, ToolType type = ToolType.Native, bool mcpAvailable = true)
        {
            Tool = YuMes.Domain.Entities.Tool.Create("search", "Search", "Search tool", type, type == ToolType.Mcp ? """{"type":"object"}""" : null);
            ProjectAgent = YuMes.Domain.Entities.ProjectAgent.Create(Project.Id, Agent.Id);
            OtherProjectAgent = YuMes.Domain.Entities.ProjectAgent.Create(Guid.NewGuid(), Agent.Id);
            var user = owner ? User.CreateOwner("owner", "owner@example.com")
                : User.CreateMember("member", "member@example.com");
            var context = new Context(user.Id, Project.Id);
            var users = TestProxy<IUserRepository>.Create((_, _) => Task.FromResult<User?>(user));
            var projects = TestProxy<IProjectRepository>.Create((method, args) => method.Name switch
            {
                nameof(IProjectRepository.IsManagerAsync) => Task.FromResult(manager),
                nameof(IProjectRepository.GetByIdAsync) => Task.FromResult<Project?>(Equals(args![0], Project.Id) ? Project : null),
                _ => throw new NotSupportedException(method.Name)
            });
            var tools = TestProxy<IToolRepository>.Create((method, args) => method.Name switch
            {
                nameof(IToolRepository.GetByIdAsync) => Task.FromResult<Tool?>(Equals(args![0], Tool.Id) ? Tool : null),
                nameof(IToolRepository.GetReferencedIdsAsync) => Task.FromResult<IReadOnlySet<Guid>>(
                    Tool.Permissions.Count > 0 || Availability.Any(item => item.ToolId == Tool.Id)
                        ? new HashSet<Guid> { Tool.Id } : new HashSet<Guid>()),
                nameof(IToolRepository.ListAsync) => Task.FromResult<IReadOnlyList<Tool>>([Tool]),
                nameof(IToolRepository.ListTrackedByIdsAsync) =>
                    Task.FromResult<IReadOnlyList<Tool>>(((IReadOnlyCollection<Guid>)args![0]!).Contains(Tool.Id) ? [Tool] : []),
                _ => throw new NotSupportedException(method.Name)
            });
            var agents = TestProxy<IAgentRepository>.Create((method, args) => method.Name switch
            {
                nameof(IAgentRepository.GetIdentityByIdAsync) =>
                    Task.FromResult<Agent?>(Equals(args![0], Agent.Id) ? Agent : null),
                nameof(IAgentRepository.ExistAllAsync) =>
                    Task.FromResult(((IReadOnlyCollection<Guid>)args![0]!).All(id => id == Agent.Id)),
                _ => throw new NotSupportedException(method.Name)
            });
            var projectAgents = TestProxy<IProjectAgentRepository>.Create((method, args) =>
            {
                Assert.Equal(nameof(IProjectAgentRepository.GetTrackedAsync), method.Name);
                return Task.FromResult<ProjectAgent?>(Equals(args![1], Agent.Id) && Equals(args[0], Project.Id) ? ProjectAgent
                    : Equals(args[1], Agent.Id) && Equals(args[0], OtherProjectAgent.ProjectId) ? OtherProjectAgent : null);
            });
            var projectTools = TestProxy<IProjectAgentToolRepository>.Create((method, args) =>
            {
                if (method.Name == nameof(IProjectAgentToolRepository.Add))
                {
                    Availability.Add(Assert.IsType<ProjectAgentTool>(args![0]));
                    return null;
                }

                if (method.Name == nameof(IProjectAgentToolRepository.ListTrackedForAgentsAsync))
                {
                    var ids = (IReadOnlyCollection<Guid>)args![0]!;
                    return Task.FromResult<IReadOnlyList<ProjectAgentTool>>(
                        Availability.Where(item => ids.Contains(item.ProjectAgentId)).ToArray());
                }

                if (method.Name == nameof(IProjectAgentToolRepository.Remove))
                {
                    Availability.Remove(Assert.IsType<ProjectAgentTool>(args![0]));
                    return null;
                }

                if (method.Name == nameof(IProjectAgentToolRepository.ListStatusesAsync))
                {
                    return Task.FromResult<IReadOnlyDictionary<Guid, ToolStatus>>(Availability
                        .Where(item => Equals(item.ProjectAgentId, args![0]))
                        .ToDictionary(item => item.ToolId, item => item.Status));
                }

                Assert.Equal(nameof(IProjectAgentToolRepository.GetTrackedAsync), method.Name);
                return Task.FromResult(Availability.SingleOrDefault(item =>
                    Equals(item.ProjectAgentId, args![0]) && Equals(item.ToolId, args[1])));
            });

            var remoteTools = TestProxy<IMcpToolRepository>.Create((method, args) =>
            {
                Assert.Equal(nameof(IMcpToolRepository.ListAvailableToolIdsForProjectAsync), method.Name);
                Assert.Equal(Project.Id, args![0]);
                Assert.Contains(Tool.Id, (IReadOnlyCollection<Guid>)args[1]!);
                McpBatchReads++;
                return Task.FromResult<IReadOnlySet<Guid>>(mcpAvailable ? new HashSet<Guid> { Tool.Id } : new HashSet<Guid>());
            });

            Manage = new(new ProjectManagementAccess(context, projects, users), projectAgents, projectTools,
                tools, remoteTools, Work);
            Status = new(projectAgents, tools, null!, null!, projectTools,
                new ProjectManagementAccess(context, projects, users), Work);
            Remove = new(tools, agents, context, users, Work);
            Assign = new(tools, agents, Work, context, users);
            Delete = new(tools, Work, context, users);
            List = new(tools, projectAgents, projectTools, null!, null!, null!);
        }
    }

    private sealed record Context(Guid? UserId, Guid? ProjectId) : IApplicationContext;

    private sealed class TestWork : IUnitOfWork
    {
        public int Saves { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken token = default)
        {
            Saves++;
            return Task.FromResult(1);
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            Func<TResult, bool> succeeded,
            Func<PersistenceFailure, TResult> onFailure,
            CancellationToken token = default) => operation(token);
    }
}

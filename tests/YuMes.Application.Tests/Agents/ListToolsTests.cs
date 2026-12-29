using System.Linq.Expressions;
using YuMes.Application.Tools.Queries;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tests.Agents;

public class ListToolsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Owner_tool_profile_reports_existing_assignments(bool assigned)
    {
        var tool = Tool.Create("search", "Search", "Search tool", ToolType.Native);
        if (assigned)
        {
            tool.GrantPermission(Guid.NewGuid());
        }

        var handler = new GetToolProfileHandler(
            null!, new Repository(tool), new AgentRepository(), null!, null!, null!);

        var result = await handler.Handle(new GetToolProfileQuery(tool.Id, null, true), default);

        Assert.NotNull(result);
        Assert.Equal(assigned, result.Profile.IsReferenced);
    }

    [Fact]
    public async Task Lists_persisted_tools_with_permissions()
    {
        var tool = Tool.Create("list_engineering_agents", "Persisted display name", "Persisted description", ToolType.Native);
        var agentId = Guid.NewGuid();
        tool.GrantPermission(agentId);
        var repository = new Repository(tool);
        var servers = new ServerRepository([]);
        var catalog = await new ListToolsHandler(repository, servers, null!).Handle(new ListToolsQuery(), default);
        var result = Assert.Single(catalog.Tools);
        Assert.Empty(catalog.Servers);
        Assert.Null(catalog.SelectedServer);
        Assert.Equal(0, servers.ListCalls);
        Assert.Equal(tool.Id, result.Id);
        Assert.Equal(tool.DisplayName, result.DisplayName);
        Assert.Equal(tool.Description, result.Description);
        Assert.Equal(agentId, Assert.Single(result.AssignedAgentIds));
    }

    [Fact]
    public async Task Profile_uses_repository_lookup()
    {
        var tool = Tool.Create("list_engineering_agents", "List agents", "Description", ToolType.Native, """{"type":"object"}""");
        var agents = new AgentRepository();
        var handler = new GetToolProfileHandler(
            TestProxy<Mediator.ISender>.Create((method, args) => throw new InvalidOperationException("Catalog profiles must not resolve project scope.")),
            new Repository(tool),
            agents,
            null!,
            null!,
            null!);
        var profile = await handler.Handle(new GetToolProfileQuery(tool.Id, null, true), default);
        Assert.NotNull(profile);
        Assert.Equal(tool.Id, profile.Profile.Tool.Id);
        Assert.Equal(tool.InputSchema, profile.Profile.Tool.InputSchema);
        Assert.Equal(agents.Summary, Assert.Single(profile.Profile.AvailableAgents));
        Assert.Null(await handler.Handle(new GetToolProfileQuery(Guid.NewGuid(), null, true), default));
        Assert.Equal(1, agents.ListCalls);
    }

    [Fact]
    public async Task Mcp_catalog_sorts_integrations_and_resolves_selected_or_fallback_server()
    {
        var z = McpServer.Create("Zulu", "https://example.org/z");
        var a = McpServer.Create("alpha", "https://example.org/a");
        var tool = Tool.Create("remote_tool", "Remote tool", "Description", ToolType.Mcp, """{"type":"object"}""");
        var tools = new Repository(tool);
        var handler = new ListToolsHandler(tools, new ServerRepository([z, a]), null!);

        var explicitSelection = await handler.Handle(new ListToolsQuery(ToolType.Mcp, z.Id), default);
        Assert.Equal(new[] { a.Id, z.Id }, explicitSelection.Servers.Select(server => server.Id));
        Assert.Equal(z.Id, explicitSelection.SelectedServer!.Id);
        Assert.Equal(z.Id, tools.LastServerId);
        Assert.Equal(tool.Id, Assert.Single(explicitSelection.Tools).Id);

        var fallback = await handler.Handle(new ListToolsQuery(ToolType.Mcp, Guid.NewGuid()), default);
        Assert.Equal(a.Id, fallback.SelectedServer!.Id);
        Assert.Equal(a.Id, tools.LastServerId);

        var defaultSelection = await handler.Handle(new ListToolsQuery(ToolType.Mcp), default);
        Assert.Equal(a.Id, defaultSelection.SelectedServer!.Id);

        var empty = await new ListToolsHandler(tools, new ServerRepository([]), null!)
            .Handle(new ListToolsQuery(ToolType.Mcp), default);
        Assert.Empty(empty.Servers);
        Assert.Null(empty.SelectedServer);
        Assert.Null(tools.LastServerId);
        Assert.Empty(empty.Tools);
    }

    [Fact]
    public async Task Global_catalog_does_not_expose_project_tool_activation()
    {
        var tool = Tool.Create("test", "Test", "Description", ToolType.Native);
        var handler = new ListToolsHandler(new Repository(tool), new ServerRepository([]), null!);
        var result = Assert.Single((await handler.Handle(new ListToolsQuery(ProjectId: Guid.NewGuid()), default)).Tools);
        Assert.Equal(tool.Id, result.Id);
        Assert.Null(typeof(ToolSummary).GetProperty("Status"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Project_tool_profile_only_lists_registered_assigned_agents(bool isOwner)
    {
        var project = Project.Create("Project");
        var tool = Tool.Create("test", "Test", "Description", ToolType.Native);
        var assigned = Guid.NewGuid();
        var unregistered = Guid.NewGuid();
        var unassigned = Guid.NewGuid();
        tool.GrantPermission(assigned);
        tool.GrantPermission(unregistered);

        var sender = TestProxy<Mediator.ISender>.Create((method, args) =>
        {
            var query = Assert.IsType<YuMes.Application.Projects.Queries.GetManageableProjectQuery>(args![0]);
            Assert.Equal(project.Id, query.ProjectId);
            return new ValueTask<Project?>(project);
        });
        var agents = TestProxy<IAgentRepository>.Create((method, args) =>
        {
            Assert.Equal(nameof(IAgentRepository.ListForProjectAsync), method.Name);
            Assert.Equal(project.Id, args![0]);
            IReadOnlyList<ProjectAgentSummary> summaries =
            [
                new(assigned, "Assigned", "Engineering", AgentStatus.Active, 1, 1),
                new(unregistered, "Unregistered", "Engineering", AgentStatus.Disabled, null, 0),
                new(unassigned, "Unassigned", "Engineering", AgentStatus.Active, 1, 0)
            ];
            return Task.FromResult(summaries);
        });
        var projectAgents = TestProxy<IProjectAgentRepository>.Create((method, args) =>
        {
            Assert.Equal(nameof(IProjectAgentRepository.ListStatusesAsync), method.Name);
            Assert.Equal(project.Id, args![0]);
            IReadOnlyDictionary<Guid, AgentStatus> registered = new Dictionary<Guid, AgentStatus>
            {
                [assigned] = AgentStatus.Active,
                [unassigned] = AgentStatus.Active
            };
            return Task.FromResult(registered);
        });

        var handler = new GetToolProfileHandler(sender, new Repository(tool), agents, null!, null!, projectAgents);
        var result = await handler.Handle(new(tool.Id, project.Id, isOwner), default);
        Assert.NotNull(result);
        Assert.Equal(project.Id, result.Project!.Id);
        Assert.Equal(assigned, Assert.Single(result.Profile.AvailableAgents).Id);
        Assert.Equal(assigned, Assert.Single(result.Profile.Tool.AssignedAgentIds));
        Assert.Equal(1, result.Profile.Tool.AssignedAgentCount);
    }

    [Fact]
    public async Task Owner_catalog_does_not_resolve_ambient_project()
    {
        var sender = TestProxy<Mediator.ISender>.Create((method, args) =>
        {
            var query = Assert.IsType<ListToolsQuery>(args![0]);
            Assert.Null(query.ProjectId);
            Assert.True(query.IncludeAssignments);
            return new ValueTask<ToolCatalogResult>(new ToolCatalogResult(query.Type, [], [], null));
        });
        var handler = new GetToolCatalogPageHandler(sender);
        var result = await handler.Handle(new(ToolType.Native, null, null, true), default);
        Assert.NotNull(result);
        Assert.Null(result.Project);
    }

    private sealed class ServerRepository(IReadOnlyList<McpServer> servers) : IMcpServerRepository
    {
        public Task<IReadOnlyList<IntegrationCatalogCounts>> GetCatalogCountsAsync(
            IReadOnlyCollection<Guid> serverIds, CancellationToken token) => throw new NotSupportedException();

        public int ListCalls { get; private set; }
        public Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token)
        {
            Assert.Null(enabled);
            ListCalls++;
            return Task.FromResult(servers);
        }
        public Task<McpServerConnectionSettings?> GetConnectionSettingsAsync(
            Guid id,
            CancellationToken token) => throw new NotSupportedException();
        public Task<string?> GetEndpointAsync(
            Guid id,
            CancellationToken token) => throw new NotSupportedException();
        public Task<McpServer?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<McpServer?> SingleOrDefaultAsync(
            Expression<Func<McpServer, bool>> predicate,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<McpServer>> ListAsync(
            int skip = 0,
            int take = 50,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public void Add(McpServer entity) => throw new NotSupportedException();
        public void Update(McpServer entity) => throw new NotSupportedException();
        public void Remove(McpServer entity) => throw new NotSupportedException();
    }

    private sealed class AgentRepository : IAgentRepository
    {
        public Task<IReadOnlyList<Agent>> ListWithVersionsAsync(IReadOnlyCollection<Guid> ids, CancellationToken token) =>
            throw new NotSupportedException();

        public AgentSummary Summary { get; } = new(Guid.NewGuid(), "Engineer", "Engineering", null, null);
        public int ListCalls { get; private set; }
        public Task<IReadOnlyList<AgentSummary>> ListAsync(CancellationToken token)
        {
            ListCalls++;
            return Task.FromResult<IReadOnlyList<AgentSummary>>([Summary]);
        }
        public Task<bool> ExistAllAsync(
            IReadOnlyCollection<Guid> ids,
            CancellationToken token = default) => throw new NotSupportedException();
        public Task<bool> ArchiveActiveVersionAsync(
            AgentVersion? previous,
            CancellationToken token) => throw new NotSupportedException();
        public Task<Agent?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<Agent?> SingleOrDefaultAsync(
            Expression<Func<Agent, bool>> predicate,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<Agent>> ListAsync(
            int skip = 0,
            int take = 50,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public void Add(Agent entity) => throw new NotSupportedException();
        public void Update(Agent entity) => throw new NotSupportedException();
        public void Remove(Agent entity) => throw new NotSupportedException();
    }

    internal sealed class Repository(Tool tool, bool enabled = false) : IToolRepository
    {
        public Task<IReadOnlyList<AuthorizedTool>> ListAuthorizedForProjectAsync(
            Guid projectId, Guid agentId, Guid userId, CancellationToken token = default) =>
            Task.FromResult<IReadOnlyList<AuthorizedTool>>(
                enabled && tool.IsActive && tool.IsAllowed(agentId) && userId != Guid.Empty &&
                tool.UserPermissions.Any(p => p.Role == UserRole.Owner)
                    ? [new(tool.Id, tool.Name, tool.Description, tool.Type, ProjectId: projectId)] : []);

        public async Task<bool> IsAuthorizedForProjectAsync(
            Guid projectId, AuthorizedTool candidate, Guid agentId, Guid userId,
            CancellationToken token = default) =>
            (await ListAuthorizedForProjectAsync(projectId, agentId, userId, token)).Contains(candidate);

        public Guid? LastServerId { get; private set; }

        public Task<IReadOnlySet<Guid>> GetReferencedIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken token) =>
            Task.FromResult<IReadOnlySet<Guid>>(tool.IsActive && ids.Contains(tool.Id) && tool.Permissions.Count > 0
                ? new HashSet<Guid> { tool.Id } : new HashSet<Guid>());

        public Task<IReadOnlyList<Tool>> ListFilteredAsync(
            ToolType type,
            Guid? serverId,
            CancellationToken token)
        {
            LastServerId = serverId;
            return Task.FromResult<IReadOnlyList<Tool>>(
                tool.Type == type && (type != ToolType.Mcp || serverId is not null) ? [tool] : []);
        }

        public Task<IReadOnlyList<Tool>> ListTrackedByIdsAsync(
            IReadOnlyCollection<Guid> ids,
            CancellationToken token = default) =>
            Task.FromResult<IReadOnlyList<Tool>>(tool.IsActive && ids.Contains(tool.Id) ? [tool] : []);
        public Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token) => Task.FromResult<IReadOnlyList<Tool>>([tool]);
        public Task<Tool?> GetNativeByNameIncludingDeletedAsync(
            string name,
            CancellationToken token = default) => throw new NotSupportedException();
        public Task<Tool?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default) => Task.FromResult<Tool?>(id == tool.Id ? tool : null);
        public Task<Tool?> SingleOrDefaultAsync(
            Expression<Func<Tool, bool>> predicate,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<Tool>> ListAsync(
            int skip = 0,
            int take = 50,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public void Add(Tool entity) => throw new NotSupportedException();
        public void Update(Tool entity) => throw new NotSupportedException();
        public void Remove(Tool entity) => throw new NotSupportedException();
    }
}

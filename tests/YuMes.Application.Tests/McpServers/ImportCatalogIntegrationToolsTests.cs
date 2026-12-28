using Mediator;
using YuMes.Agentic.Mcp;
using YuMes.Agentic.Mcp.Authentication;
using YuMes.Application.McpServers.Commands;
using YuMes.Application.McpServers.Models;
using YuMes.Application.Tests.Agents;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.McpServers;

public sealed class ImportCatalogIntegrationToolsTests
{
    [Fact]
    public async Task Owner_imports_only_selected_discovered_tools_without_a_project()
    {
        var fixture = new Fixture(McpAuthenticationType.BearerToken);

        var imported = await fixture.Handler.Handle(
            new ImportCatalogIntegrationToolsCommand(
                fixture.Server.Id, ["available_tool"], new McpCredentialInput("test-token", null, null, null, null)),
            CancellationToken.None);

        Assert.True(imported);
        Assert.Equal("test-token", Assert.IsType<BearerCredential>(fixture.Discovery.Credential).Token);
        Assert.Equal(new Uri(fixture.Server.Endpoint), fixture.Discovery.Connection?.Endpoint);
        Assert.Equal(1, fixture.ToolAdds);
        Assert.Equal(1, fixture.RemoteAdds);
        Assert.Equal(1, fixture.Work.SaveCalls);
    }

    [Fact]
    public async Task Non_owner_is_rejected_before_discovery()
    {
        var fixture = new Fixture(McpAuthenticationType.None, owner: false);

        Assert.False(await fixture.Handler.Handle(
            new ImportCatalogIntegrationToolsCommand(fixture.Server.Id, ["available_tool"]), CancellationToken.None));
        Assert.Equal(0, fixture.ServerLookups);
        Assert.Null(fixture.Discovery.Connection);
        Assert.Equal(0, fixture.Work.SaveCalls);
    }

    [Theory]
    [InlineData("missing_tool")]
    [InlineData("invalid name")]
    public async Task Invalid_or_undiscovered_selection_is_not_saved(string name)
    {
        var fixture = new Fixture(McpAuthenticationType.None);

        Assert.False(await fixture.Handler.Handle(
            new ImportCatalogIntegrationToolsCommand(fixture.Server.Id, [name]), CancellationToken.None));
        Assert.Equal(0, fixture.ToolAdds);
        Assert.Equal(0, fixture.RemoteAdds);
        Assert.Equal(0, fixture.Work.SaveCalls);
    }

    [Fact]
    public async Task Duplicate_selection_is_rejected_before_discovery()
    {
        var fixture = new Fixture(McpAuthenticationType.None);

        Assert.False(await fixture.Handler.Handle(
            new ImportCatalogIntegrationToolsCommand(fixture.Server.Id, ["available_tool", "available_tool"]),
            CancellationToken.None));
        Assert.Null(fixture.Discovery.Connection);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Changed_or_disabled_connection_is_not_saved(bool disabled)
    {
        var fixture = new Fixture(McpAuthenticationType.None);
        fixture.CurrentSettings = disabled ? null
            : new McpServerConnectionSettings(fixture.Server.Endpoint, McpAuthenticationType.ApiKey);

        Assert.False(await fixture.Handler.Handle(
            new ImportCatalogIntegrationToolsCommand(fixture.Server.Id, ["available_tool"]), CancellationToken.None));
        Assert.Equal(0, fixture.ToolAdds);
        Assert.Equal(0, fixture.Work.SaveCalls);
    }

    [Fact]
    public async Task Changed_connection_since_selection_is_rejected_before_discovery()
    {
        var fixture = new Fixture(McpAuthenticationType.None);
        var previous = new McpServerConnectionSettings("https://other.example.org/mcp", McpAuthenticationType.None);

        Assert.False(await fixture.Handler.Handle(
            new ImportCatalogIntegrationToolsCommand(fixture.Server.Id, ["available_tool"], ExpectedConnection: previous),
            CancellationToken.None));
        Assert.Null(fixture.Discovery.Connection);
        Assert.Equal(0, fixture.Work.SaveCalls);
    }

    [Fact]
    public async Task Missing_credentials_are_rejected_before_discovery()
    {
        var fixture = new Fixture(McpAuthenticationType.BearerToken);

        await Assert.ThrowsAsync<ArgumentException>(async () => await fixture.Handler.Handle(
            new ImportCatalogIntegrationToolsCommand(fixture.Server.Id, ["available_tool"]), CancellationToken.None));
        Assert.Null(fixture.Discovery.Connection);
        Assert.Equal(0, fixture.Work.SaveCalls);
    }

    private sealed class Fixture
    {
        public McpServer Server { get; }
        public McpServerConnectionSettings? CurrentSettings { get; set; }
        public RecordingDiscovery Discovery { get; } = new();
        public InlineUnitOfWork Work { get; } = new();
        public ImportCatalogIntegrationToolsHandler Handler { get; }
        public int ServerLookups { get; private set; }
        public int ToolAdds { get; private set; }
        public int RemoteAdds { get; private set; }

        public Fixture(McpAuthenticationType authenticationType, bool owner = true)
        {
            Server = McpServer.Create("Test server", "https://example.org/mcp", authenticationType);
            CurrentSettings = new(Server.Endpoint, authenticationType);
            var user = owner ? User.CreateOwner("owner", "owner@example.com")
                : User.CreateMember("member", "member@example.com");
            var application = TestProxy<IApplicationContext>.Create((method, _) =>
                method.Name == "get_UserId" ? user.Id : throw new NotSupportedException(method.Name));
            var users = TestProxy<IUserRepository>.Create((method, _) =>
                method.Name == nameof(IUserRepository.GetByIdAsync)
                    ? Task.FromResult<User?>(user) : throw new NotSupportedException(method.Name));
            var servers = TestProxy<IMcpServerRepository>.Create((method, _) => method.Name switch
            {
                nameof(IMcpServerRepository.GetByIdAsync) => GetServer(),
                nameof(IMcpServerRepository.GetConnectionSettingsAsync) => Task.FromResult(CurrentSettings),
                _ => throw new NotSupportedException(method.Name)
            });
            var remoteTools = TestProxy<IMcpToolRepository>.Create((method, _) => method.Name switch
            {
                nameof(IMcpToolRepository.ListByServerIdAsync) => Task.FromResult<IReadOnlyList<McpTool>>([]),
                nameof(IMcpToolRepository.Add) => AddRemote(),
                _ => throw new NotSupportedException(method.Name)
            });
            var tools = TestProxy<IToolRepository>.Create((method, _) =>
                method.Name == nameof(IToolRepository.Add) ? AddTool()
                    : throw new NotSupportedException(method.Name));
            var discoveryHandler = new DiscoverMcpToolsHandler(Discovery);
            var sender = TestProxy<ISender>.Create((method, args) =>
                args?[0] is DiscoverMcpToolsQuery query
                    ? discoveryHandler.Handle(query, (CancellationToken)args[1]!)
                    : throw new NotSupportedException(method.Name));

            Handler = new(sender, servers, remoteTools, tools, Work, application, users);
        }

        private Task<McpServer?> GetServer()
        {
            ServerLookups++;
            return Task.FromResult<McpServer?>(Server);
        }

        private object? AddTool()
        {
            ToolAdds++;
            return null;
        }

        private object? AddRemote()
        {
            RemoteAdds++;
            return null;
        }
    }

    private sealed class RecordingDiscovery : IMcpToolDiscovery
    {
        public McpConnectionOptions? Connection { get; private set; }
        public McpCredential? Credential { get; private set; }

        public async Task<IReadOnlyList<McpToolMetadata>> DiscoverAsync(
            McpConnectionOptions connection,
            IMcpCredentialProvider? credentialProvider = null,
            CancellationToken cancellationToken = default)
        {
            Connection = connection;
            if (credentialProvider is not null)
            {
                Credential = await credentialProvider.GetCredentialAsync(connection, cancellationToken);
            }

            return [new McpToolMetadata("available_tool", "Available tool", """{"type":"object"}""")];
        }
    }

    private sealed class InlineUnitOfWork : IUnitOfWork
    {
        public int SaveCalls { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken token = default)
        {
            SaveCalls++;
            return Task.FromResult(1);
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            Func<TResult, bool> succeeded,
            Func<PersistenceFailure, TResult> onFailure,
            CancellationToken token = default) => operation(token);
    }
}

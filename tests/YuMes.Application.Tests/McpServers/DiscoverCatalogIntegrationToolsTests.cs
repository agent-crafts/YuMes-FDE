using Mediator;
using YuMes.Agentic.Mcp;
using YuMes.Agentic.Mcp.Authentication;
using YuMes.Application.McpServers.Models;
using YuMes.Application.McpServers.Queries;
using YuMes.Application.Tests.Agents;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.McpServers;

public sealed class DiscoverCatalogIntegrationToolsTests
{
    [Theory]
    [InlineData(McpAuthenticationType.None)]
    [InlineData(McpAuthenticationType.BearerToken)]
    [InlineData(McpAuthenticationType.Basic)]
    [InlineData(McpAuthenticationType.ApiKey)]
    public async Task Owner_discovers_with_the_registered_endpoint_and_temporary_credentials(
        McpAuthenticationType authenticationType)
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp", authenticationType);
        var discovery = new RecordingDiscovery();
        var handler = CreateHandler(User.CreateOwner("owner", "owner@example.com"), server, discovery);
        var credentials = new McpCredentialInput("test-token", "test-user", "test-password", "X-API-Key", "test-key");
        using var cancellation = new CancellationTokenSource();

        var result = await handler.Handle(
            new DiscoverCatalogIntegrationToolsQuery(server.Id, credentials), cancellation.Token);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(new Uri(server.Endpoint), discovery.Connection?.Endpoint);
        Assert.Equal(cancellation.Token, discovery.Token);
        switch (authenticationType)
        {
            case McpAuthenticationType.None:
                Assert.Null(discovery.Credential);
                break;
            case McpAuthenticationType.BearerToken:
                Assert.Equal("test-token", Assert.IsType<BearerCredential>(discovery.Credential).Token);
                break;
            case McpAuthenticationType.Basic:
                var basic = Assert.IsType<BasicCredential>(discovery.Credential);
                Assert.Equal("test-user", basic.Username);
                Assert.Equal("test-password", basic.Password);
                break;
            case McpAuthenticationType.ApiKey:
                var key = Assert.IsType<ApiKeyCredential>(discovery.Credential);
                Assert.Equal("X-API-Key", key.HeaderName);
                Assert.Equal("test-key", key.Key);
                break;
        }
    }

    [Fact]
    public async Task Non_owner_is_rejected_before_server_lookup_or_discovery()
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp");
        var discovery = new RecordingDiscovery();
        var handler = CreateHandler(User.CreateMember("member", "member@example.com"), server, discovery);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(async () =>
            await handler.Handle(new DiscoverCatalogIntegrationToolsQuery(server.Id), CancellationToken.None));

        Assert.Null(discovery.Connection);
    }

    [Fact]
    public async Task Inactive_user_is_rejected()
    {
        var user = User.CreateMember("member", "member@example.com");
        user.Deactivate();
        var server = McpServer.Create("Test server", "https://example.org/mcp");
        var discovery = new RecordingDiscovery();
        var handler = CreateHandler(user, server, discovery);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(async () =>
            await handler.Handle(new DiscoverCatalogIntegrationToolsQuery(server.Id), CancellationToken.None));

        Assert.Null(discovery.Connection);
    }

    [Fact]
    public async Task Changed_connection_is_rejected_before_discovery()
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp", McpAuthenticationType.BearerToken);
        var discovery = new RecordingDiscovery();
        var handler = CreateHandler(User.CreateOwner("owner", "owner@example.com"), server, discovery);
        var previous = new McpServerConnectionSettings("https://other.example.org/mcp", server.AuthenticationType);

        Assert.Null(await handler.Handle(
            new DiscoverCatalogIntegrationToolsQuery(server.Id, ExpectedConnection: previous), CancellationToken.None));
        Assert.Null(discovery.Connection);
    }

    [Fact]
    public async Task Missing_or_deleted_server_is_not_discovered()
    {
        var owner = User.CreateOwner("owner", "owner@example.com");
        var server = McpServer.Create("Test server", "https://example.org/mcp");
        var discovery = new RecordingDiscovery();
        var handler = CreateHandler(owner, server, discovery);

        Assert.Null(await handler.Handle(
            new DiscoverCatalogIntegrationToolsQuery(Guid.NewGuid()), CancellationToken.None));

        server.SoftDelete();
        Assert.Null(await handler.Handle(
            new DiscoverCatalogIntegrationToolsQuery(server.Id), CancellationToken.None));
        Assert.Null(discovery.Connection);
    }

    [Fact]
    public async Task Missing_or_expired_credentials_are_rejected_before_connection()
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp", McpAuthenticationType.BearerToken);
        var discovery = new RecordingDiscovery();
        var handler = CreateHandler(User.CreateOwner("owner", "owner@example.com"), server, discovery);

        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await handler.Handle(new DiscoverCatalogIntegrationToolsQuery(server.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await handler.Handle(
                new DiscoverCatalogIntegrationToolsQuery(
                    server.Id,
                    new McpCredentialInput("test-token", null, null, null, null),
                    DateTimeOffset.UtcNow.AddMinutes(-1)),
                CancellationToken.None));

        Assert.Null(discovery.Connection);
    }

    private static DiscoverCatalogIntegrationToolsHandler CreateHandler(
        User user,
        McpServer server,
        RecordingDiscovery discovery)
    {
        var application = TestProxy<IApplicationContext>.Create((method, _) =>
            method.Name == "get_UserId" ? user.Id : throw new NotSupportedException(method.Name));
        var users = TestProxy<IUserRepository>.Create((method, _) =>
            method.Name == nameof(IUserRepository.GetByIdAsync)
                ? Task.FromResult<User?>(user)
                : throw new NotSupportedException(method.Name));
        var discoveryHandler = new DiscoverMcpToolsHandler(discovery);
        var sender = TestProxy<ISender>.Create((method, args) => args?[0] switch
        {
            GetMcpServerQuery query => new ValueTask<McpServer?>(query.ServerId == server.Id ? server : null),
            DiscoverMcpToolsQuery query => discoveryHandler.Handle(query, (CancellationToken)args[1]!),
            _ => throw new NotSupportedException(method.Name)
        });

        return new DiscoverCatalogIntegrationToolsHandler(sender, application, users);
    }

    private sealed class RecordingDiscovery : IMcpToolDiscovery
    {
        public McpConnectionOptions? Connection { get; private set; }
        public McpCredential? Credential { get; private set; }
        public CancellationToken Token { get; private set; }

        public async Task<IReadOnlyList<McpToolMetadata>> DiscoverAsync(
            McpConnectionOptions connection,
            IMcpCredentialProvider? credentialProvider = null,
            CancellationToken cancellationToken = default)
        {
            Connection = connection;
            Token = cancellationToken;
            if (credentialProvider is not null)
            {
                Credential = await credentialProvider.GetCredentialAsync(connection, cancellationToken);
            }

            return [new McpToolMetadata("test_tool", "Test tool", """{"type":"object"}""")];
        }
    }
}

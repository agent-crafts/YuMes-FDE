using Microsoft.Extensions.Logging;
using YuMes.Agentic.Mcp;
using YuMes.Agentic.Context;
using YuMes.Agentic.Tools;
using YuMes.Application.Tests.Agents;
using YuMes.Application.Tools;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tests.Tools;

public sealed class AuthorizedToolProviderTests
{
    private static readonly Guid ProjectId = Guid.NewGuid();

    [Fact]
    public async Task Missing_project_scope_denies_tool_resolution()
    {
        var provider = CreateProvider([], [], new RecordingLogger());
        Assert.Empty(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Rejects_catalog_entries_without_matching_project_scope(bool missingScope)
    {
        var entry = new AuthorizedTool(Guid.NewGuid(), "native_tool", "A native tool.", ToolType.Native,
            ProjectId: missingScope ? null : Guid.NewGuid());
        var catalog = TestProxy<IToolRepository>.Create((method, _) =>
        {
            Assert.Equal(nameof(IToolRepository.ListAuthorizedForProjectAsync), method.Name);
            return Task.FromResult<IReadOnlyList<AuthorizedTool>>([entry]);
        });

        var provider = new AuthorizedToolProvider(catalog, [new NativeTool("native_tool")], new RecordingLogger());

        Assert.Empty(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId));
    }

    [Fact]
    public async Task Resolves_authorized_native_definition_and_preserves_invocation_authorization()
    {
        var toolId = Guid.NewGuid();
        var authorizationChecks = 0;
        var logger = new RecordingLogger();
        var provider = CreateProvider(
            [
                new AuthorizedTool(toolId, "native_tool", "A native tool.", ToolType.Native)
            ],
            [new NativeTool("native_tool")],
            logger,
            (_, _) =>
            {
                authorizationChecks++;
                return Task.FromResult(true);
            });

        var resolved = await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId);
        var tool = Assert.IsType<FunctionDefinition>(Assert.Single(resolved));

        Assert.Equal("native_tool", tool.Name);
        Assert.True(await tool.Authorize!(default));
        Assert.Equal(1, authorizationChecks);
        Assert.Empty(logger.Entries);
    }

    [Theory]
    [InlineData(McpAuthenticationType.None, false)]
    [InlineData(McpAuthenticationType.BearerToken, true)]
    [InlineData(McpAuthenticationType.Basic, true)]
    [InlineData(McpAuthenticationType.ApiKey, true)]
    public async Task Resolves_complete_mcp_definition(
        McpAuthenticationType authenticationType,
        bool requiresCredentialReference)
    {
        var serverId = Guid.NewGuid();
        var logger = new RecordingLogger();
        var provider = CreateProvider(
            [
                new AuthorizedTool(
                    Guid.NewGuid(),
                    "remote_tool",
                    "A remote tool.",
                    ToolType.Mcp,
                    "https://mcp.example.test",
                    "remote_tool",
                    serverId,
                    authenticationType)
            ],
            [],
            logger);

        var tool = Assert.IsType<McpToolDefinition>(
            Assert.Single(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId)));

        Assert.Equal(
            requiresCredentialReference ? $"{ProjectId:D}:{serverId:D}" : null,
            tool.Connection.CredentialReference);
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task Warns_when_an_authorized_native_tool_has_no_registered_implementation()
    {
        var toolId = Guid.NewGuid();
        var logger = new RecordingLogger();
        var provider = CreateProvider(
            [
                new AuthorizedTool(toolId, "missing_native", "Must not be logged.", ToolType.Native)
            ],
            [],
            logger);

        Assert.Empty(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId));

        var warning = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Contains(toolId.ToString(), warning.Message);
        Assert.Contains("missing_native", warning.Message);
        Assert.Contains("No native implementation is registered.", warning.Message);
        Assert.DoesNotContain("Must not be logged.", warning.Message);
    }

    [Theory]
    [InlineData("endpoint", "MCP endpoint is missing.")]
    [InlineData("remote name", "MCP remote tool name is missing.")]
    [InlineData("server", "MCP server identifier is missing or invalid.")]
    public async Task Warns_with_a_specific_reason_for_incomplete_mcp_metadata(
        string missingField,
        string expectedReason)
    {
        var logger = new RecordingLogger();
        var secretEndpoint = "https://mcp.example.test/private?token=must-not-be-logged";
        var tool = new AuthorizedTool(
            Guid.NewGuid(),
            "remote_tool",
            "Sensitive tool description.",
            ToolType.Mcp,
            missingField == "endpoint" ? null : secretEndpoint,
            missingField == "remote name" ? null : "remote_tool",
            missingField == "server" ? null : Guid.NewGuid(),
            McpAuthenticationType.ApiKey);
        var provider = CreateProvider([tool], [], logger);

        Assert.Empty(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId));

        var warning = Assert.Single(logger.Entries);
        Assert.Contains(expectedReason, warning.Message);
        Assert.DoesNotContain(secretEndpoint, warning.Message);
        Assert.DoesNotContain("Sensitive tool description.", warning.Message);
    }

    [Theory]
    [InlineData("not a URL", "MCP endpoint is malformed.")]
    [InlineData(
        "https://mcp.example.test:8443/private?token=must-not-be-logged",
        "MCP endpoint violates connection security requirements.")]
    [InlineData(
        "https://localhost/private?token=must-not-be-logged",
        "MCP endpoint violates connection security requirements.")]
    public async Task Throws_sanitized_errors_for_malformed_or_disallowed_mcp_endpoints(string endpoint, string message)
    {
        var logger = new RecordingLogger();
        var provider = CreateProvider(
            [
                new AuthorizedTool(
                    Guid.NewGuid(),
                    "remote_tool",
                    "Sensitive tool description.",
                    ToolType.Mcp,
                    endpoint,
                    "remote_tool",
                    Guid.NewGuid(),
                    McpAuthenticationType.BearerToken)
            ],
            [],
            logger);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId));

        Assert.Equal(message, error.Message);
        Assert.DoesNotContain(endpoint, error.Message);
        Assert.DoesNotContain("Sensitive tool description.", error.Message);
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task Warns_when_mcp_server_identifier_is_empty()
    {
        var logger = new RecordingLogger();
        var provider = CreateProvider(
            [
                new AuthorizedTool(
                    Guid.NewGuid(),
                    "remote_tool",
                    "A remote tool.",
                    ToolType.Mcp,
                    "https://mcp.example.test",
                    "remote_tool",
                    Guid.Empty,
                    McpAuthenticationType.BearerToken)
            ],
            [],
            logger);

        Assert.Empty(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId));

        var warning = Assert.Single(logger.Entries);
        Assert.Contains("MCP server identifier is missing or invalid.", warning.Message);
    }

    [Fact]
    public async Task Warns_for_unsupported_mcp_authentication_without_logging_sensitive_configuration()
    {
        const string sensitiveEndpoint = "https://mcp.example.test/private?token=must-not-be-logged";
        const string sensitiveDescription = "Sensitive tool description.";
        var logger = new RecordingLogger();
        var provider = CreateProvider(
            [
                new AuthorizedTool(
                    Guid.NewGuid(),
                    "remote_tool",
                    sensitiveDescription,
                    ToolType.Mcp,
                    sensitiveEndpoint,
                    "remote_tool",
                    Guid.NewGuid(),
                    (McpAuthenticationType)999)
            ],
            [],
            logger);

        Assert.Empty(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId));

        var warning = Assert.Single(logger.Entries);
        Assert.Contains("MCP authentication type is unsupported.", warning.Message);
        Assert.DoesNotContain(sensitiveEndpoint, warning.Message);
        Assert.DoesNotContain(sensitiveDescription, warning.Message);
    }

    [Fact]
    public async Task Does_not_warn_for_tools_excluded_by_authorization()
    {
        var logger = new RecordingLogger();
        var provider = CreateProvider([], [], logger);

        Assert.Empty(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId));
        Assert.Empty(logger.Entries);
    }

    [Theory]
    [InlineData(ToolType.Native)]
    [InlineData(ToolType.Mcp)]
    public async Task Execution_revocation_denies_subsequent_tool_authorization(ToolType type)
    {
        var executionAllowed = true;
        var toolAllowed = true;
        var catalogChecks = 0;
        var entry = new AuthorizedTool(Guid.NewGuid(), "test_tool", "Test tool.", type,
            "https://mcp.example.test", "remote_tool", Guid.NewGuid(), McpAuthenticationType.None);
        var provider = CreateProvider([entry], [new NativeTool("test_tool")], new RecordingLogger(),
            (_, _) =>
            {
                catalogChecks++;
                return Task.FromResult(toolAllowed);
            });

        var tool = Assert.Single(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default,
            _ => Task.FromResult(executionAllowed), ProjectId));

        Assert.True(await tool.Authorize!(default));

        executionAllowed = false;
        Assert.False(await tool.Authorize!(default));
        Assert.Equal(1, catalogChecks);

        executionAllowed = true;
        toolAllowed = false;
        Assert.False(await tool.Authorize!(default));
        Assert.Equal(2, catalogChecks);
    }

    [Fact]
    public async Task Project_context_contains_only_declared_values_for_authorized_integrations()
    {
        var serverId = Guid.NewGuid();
        var entry = new AuthorizedTool(Guid.NewGuid(), "read_issue", "Read an issue.", ToolType.Mcp,
            "https://mcp.example.test", "read_issue", serverId, ProjectId: ProjectId);
        var catalog = TestProxy<IToolRepository>.Create((method, _) =>
        {
            Assert.Equal(nameof(IToolRepository.ListAuthorizedForProjectAsync), method.Name);
            return Task.FromResult<IReadOnlyList<AuthorizedTool>>([entry]);
        });
        var integration = new ProjectMcpServerItem(serverId, "GitHub", "github", true,
            """{"repository":"org/repo","unknown":"ignored"}""", McpAuthenticationType.None, false, null)
        {
            ConfigurationFields = """{"repository":{"label":"Repository","placeholder":""}}"""
        };
        var integrations = TestProxy<IProjectMcpServerRepository>.Create((method, args) =>
        {
            Assert.Equal(nameof(IProjectMcpServerRepository.ListAsync), method.Name);
            Assert.Equal(ProjectId, (Guid)args![0]!);
            return Task.FromResult<IReadOnlyList<ProjectMcpServerItem>>([integration]);
        });
        var provider = new AuthorizedToolProvider(catalog, [], new RecordingLogger(), integrations);
        var context = await provider.AddProjectIntegrationContextAsync(
            new AgentContext(), ProjectId, Guid.NewGuid(), Guid.NewGuid(), default);

        var item = Assert.Single(context.Items);
        Assert.Contains("org/repo", item.Content);
        Assert.DoesNotContain("unknown", item.Content);
    }

    [Fact]
    public async Task Mcp_tools_do_not_bind_project_values_to_tool_arguments()
    {
        var entry = new AuthorizedTool(Guid.NewGuid(), "read_issue", "Read an issue.", ToolType.Mcp,
            "https://mcp.example.test", "read_issue", Guid.NewGuid(), ProjectId: ProjectId);
        var provider = CreateProvider([entry], [], new RecordingLogger());
        var tool = Assert.IsType<McpToolDefinition>(
            Assert.Single(await provider.ResolveAsync(Guid.NewGuid(), Guid.NewGuid(), default, projectId: ProjectId)));

        Assert.Null(tool.GetConfiguredArguments);
    }

    private static AuthorizedToolProvider CreateProvider(
        IReadOnlyList<AuthorizedTool> authorizedTools,
        IEnumerable<IFunctionProvider> nativeTools,
        RecordingLogger logger,
        Func<AuthorizedTool, CancellationToken, Task<bool>>? authorize = null)
    {
        var catalog = TestProxy<IToolRepository>.Create((method, args) => method.Name switch
        {
            nameof(IToolRepository.ListAuthorizedForProjectAsync) =>
                Task.FromResult<IReadOnlyList<AuthorizedTool>>(authorizedTools
                    .Select(tool => tool with { ProjectId = tool.ProjectId ?? (Guid)args![0]! }).ToArray()),
            nameof(IToolRepository.IsAuthorizedForProjectAsync) =>
                authorize!((AuthorizedTool)args![1]!, (CancellationToken)args[4]!),
            _ => throw new NotSupportedException(method.Name)
        });

        return new AuthorizedToolProvider(catalog, nativeTools, logger);
    }

    private sealed class NativeTool(string name) : IFunctionProvider
    {
        public FunctionDefinition GetDefinition() =>
            new(name, "A test tool.", (Func<string>)(() => "result"));
    }

    private sealed class RecordingLogger : ILogger<AuthorizedToolProvider>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Entries.Add((logLevel, formatter(state, exception)));
        }
    }
}

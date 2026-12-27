using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using YuMes.Agentic.Tools;
using YuMes.Application.Tests.Agents;
using YuMes.Application.Tools;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tests.Tools;

public sealed class ListEngineeringAgentsToolTests
{
    [Fact]
    public async Task Returns_only_agents_enabled_in_explicit_project()
    {
        var projectId = Guid.NewGuid();
        var agentId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var enabled = new ProjectAgentSummary(Guid.NewGuid(), "Enabled", "Engineering", AgentStatus.Active, 1, 0);
        var disabled = new ProjectAgentSummary(Guid.NewGuid(), "Disabled", "Engineering", AgentStatus.Disabled, 1, 0);
        var agents = TestProxy<IAgentRepository>.Create((method, args) =>
        {
            Assert.Equal(nameof(IAgentRepository.ListForProjectAsync), method.Name);
            Assert.Equal(projectId, args![0]);
            return Task.FromResult<IReadOnlyList<ProjectAgentSummary>>([enabled, disabled]);
        });

        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton(agents);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var native = Assert.Single(scope.ServiceProvider.GetServices<IFunctionProvider>());
        var metadata = native.GetDefinition();
        Assert.Equal("list_engineering_agents", metadata.Name);
        var catalog = TestProxy<IToolRepository>.Create((method, args) =>
        {
            Assert.Equal(projectId, args![0]);
            return method.Name switch
            {
                nameof(IToolRepository.ListAuthorizedForProjectAsync) =>
                    Task.FromResult<IReadOnlyList<AuthorizedTool>>(
                        [new(Guid.NewGuid(), metadata.Name, metadata.Description, ToolType.Native, ProjectId: projectId)]),
                nameof(IToolRepository.IsAuthorizedForProjectAsync) => Task.FromResult(true),
                _ => throw new NotSupportedException(method.Name)
            };
        });
        var resolver = new AuthorizedToolProvider(catalog, [native], NullLogger<AuthorizedToolProvider>.Instance);
        var tool = Assert.IsType<FunctionDefinition>(
            Assert.Single(await resolver.ResolveAsync(agentId, userId, default, projectId: projectId)));
        Assert.True(await tool.Authorize!(default));

        var task = Assert.IsAssignableFrom<Task>(tool.Handler.DynamicInvoke(CancellationToken.None));
        await task;
        var result = Assert.IsAssignableFrom<System.Collections.IEnumerable>(
            task.GetType().GetProperty("Result")!.GetValue(task));
        var member = Assert.Single(result.Cast<object>());
        Assert.Equal(enabled.Id, member.GetType().GetProperty("Id")!.GetValue(member));
    }

    [Fact]
    public async Task Catalog_definition_does_not_execute_without_project_scope()
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton(TestProxy<IAgentRepository>.Create((method, _) =>
            throw new InvalidOperationException(method.Name)));
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var definition = Assert.Single(scope.ServiceProvider.GetServices<IFunctionProvider>()).GetDefinition();

        var task = Assert.IsAssignableFrom<Task>(definition.Handler.DynamicInvoke(CancellationToken.None));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => task);
    }
}

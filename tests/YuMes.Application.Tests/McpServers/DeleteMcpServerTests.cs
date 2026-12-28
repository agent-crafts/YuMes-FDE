using YuMes.Application.McpServers.Commands;
using YuMes.Application.Tests.Agents;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.McpServers;

public sealed class DeleteMcpServerTests
{
    [Theory]
    [InlineData(true, IntegrationManagementResult.InUse)]
    [InlineData(false, IntegrationManagementResult.Saved)]
    public async Task Integration_deletion_checks_all_registered_tools(
        bool inUse, IntegrationManagementResult expected)
    {
        var server = McpServer.Create("Search", "https://example.com/mcp");
        var tool = Tool.Create("search", "Search", "Search tool", ToolType.Mcp, "{\"type\":\"object\"}");
        var remote = McpTool.Create(tool, server, "search");
        var servers = TestProxy<IMcpServerRepository>.Create((method, _) =>
            method.Name == nameof(IMcpServerRepository.GetByIdAsync)
                ? Task.FromResult<McpServer?>(server)
                : throw new NotSupportedException(method.Name));
        var remotes = TestProxy<IMcpToolRepository>.Create((method, _) =>
            method.Name == nameof(IMcpToolRepository.ListByServerIdAsync)
                ? Task.FromResult<IReadOnlyList<McpTool>>([remote])
                : throw new NotSupportedException(method.Name));
        var tools = TestProxy<IToolRepository>.Create((method, _) =>
            method.Name == nameof(IToolRepository.GetReferencedIdsAsync)
                ? Task.FromResult<IReadOnlySet<Guid>>(inUse ? new HashSet<Guid> { tool.Id } : new HashSet<Guid>())
                : throw new NotSupportedException(method.Name));
        var handler = new DeleteMcpServerHandler(servers, remotes, tools, new TestWork());

        var result = await handler.Handle(new(server.Id, server.Name), default);

        Assert.Equal(expected, result);
        Assert.Equal(inUse, server.IsActive);
    }

    private sealed class TestWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken token = default) => Task.FromResult(1);

        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            Func<TResult, bool> succeeded,
            Func<PersistenceFailure, TResult> onFailure,
            CancellationToken token = default) => operation(token);
    }
}

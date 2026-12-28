using Mediator;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.McpServers.Commands;

public sealed record DeleteMcpServerCommand(Guid ServerId, string? ConfirmationName) : ICommand<IntegrationManagementResult>;

public sealed class DeleteMcpServerHandler(
    IMcpServerRepository servers, IMcpToolRepository remoteTools, IToolRepository tools, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteMcpServerCommand, IntegrationManagementResult>
{
    public async ValueTask<IntegrationManagementResult> Handle(DeleteMcpServerCommand command, CancellationToken token) =>
        await unitOfWork.ExecuteAsync(async ct =>
        {
            var server = await servers.GetByIdAsync(command.ServerId, ct);
            if (server is null) return IntegrationManagementResult.NotFound;
            if (!string.Equals(server.Name, command.ConfirmationName, StringComparison.Ordinal))
                return IntegrationManagementResult.Invalid;
            var registered = await remoteTools.ListByServerIdAsync(server.Id, ct);
            var referenced = await tools.GetReferencedIdsAsync(registered.Select(tool => tool.ToolId).ToArray(), ct);
            if (referenced.Count > 0)
                return IntegrationManagementResult.InUse;

            server.SoftDelete();
            return IntegrationManagementResult.Saved;
        }, IntegrationManagementResult.Saved, _ => IntegrationManagementResult.Failed, token);
}

using Mediator;
using YuMes.Application.Tools.Commands;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Mcp.Commands;

public sealed record RemoveMcpServerToolCommand(Guid ServerId, Guid ToolId, string ConfirmationName) : ICommand<ToolManagementResult>;

public sealed class RemoveMcpServerToolHandler(
    IMcpToolRepository remoteTools,
    IToolRepository tools,
    IUnitOfWork unitOfWork) : ICommandHandler<RemoveMcpServerToolCommand, ToolManagementResult>
{
    public async ValueTask<ToolManagementResult> Handle(RemoveMcpServerToolCommand command, CancellationToken token) =>
        await unitOfWork.ExecuteAsync(async ct =>
        {
            var remote = await remoteTools.GetByToolIdAsync(command.ToolId, ct);
            if (remote is null || remote.McpServerId != command.ServerId)
                return ToolManagementResult.NotFound;

            var tool = await tools.GetByIdAsync(command.ToolId, ct);
            if (tool is null || !string.Equals(tool.DisplayName, command.ConfirmationName, StringComparison.Ordinal))
                return ToolManagementResult.ConfirmationMismatch;

            var referenced = await tools.GetReferencedIdsAsync([tool.Id], ct);
            if (referenced.Contains(tool.Id))
                return ToolManagementResult.InUse;

            tool.SoftDelete();
            return ToolManagementResult.Saved;
        }, ToolManagementResult.Saved, _ => ToolManagementResult.Conflict, token);
}

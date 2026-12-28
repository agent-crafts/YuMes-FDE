using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Services;
using YuMes.Application.Tools.Mcp.Helpers;
using Mediator;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Mcp.Commands;

public sealed record AddMcpServerToolsCommand(Guid ServerId, string[] Selected, Guid? ProjectId = null) : ICommand<bool>;

public sealed class AddMcpServerToolsHandler(
    ISender sender,
    IMcpServerRepository servers,
    IMcpToolRepository remoteTools,
    IToolRepository tools,
    IUnitOfWork unitOfWork,
    IApplicationContext context,
    IUserRepository users) : ICommandHandler<AddMcpServerToolsCommand, bool>
{
    public async ValueTask<bool> Handle(AddMcpServerToolsCommand command, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(context, users, token)) return false;
        if (!McpToolImport.IsValidSelection(command.Selected))
            return false;

        var server = await servers.GetByIdAsync(command.ServerId, token);
        if (server is null)
            return false;

        if (!server.IsActive)
        {
            return false;
        }

        var connection = new McpServerConnectionSettings(server.Endpoint, server.AuthenticationType);
        var discovered = await sender.Send(new DiscoverMcpServerToolsQuery(server, command.ProjectId), token);

        return await McpToolImport.SaveAsync(
            server, connection, command.Selected, discovered, servers, remoteTools, tools, unitOfWork, token);
    }
}

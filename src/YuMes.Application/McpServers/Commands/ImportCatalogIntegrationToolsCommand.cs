using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Application.McpServers.Models;
using YuMes.Application.Tools.Mcp.Helpers;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.McpServers.Commands;

public sealed record ImportCatalogIntegrationToolsCommand(
    Guid ServerId,
    string[] Selected,
    McpCredentialInput? Credentials = null,
    DateTimeOffset? ExpiresAtUtc = null,
    McpServerConnectionSettings? ExpectedConnection = null) : ICommand<bool>
{
    public override string ToString() => nameof(ImportCatalogIntegrationToolsCommand);
}

public sealed class ImportCatalogIntegrationToolsHandler(
    ISender sender,
    IMcpServerRepository servers,
    IMcpToolRepository remoteTools,
    IToolRepository tools,
    IUnitOfWork unitOfWork,
    IApplicationContext application,
    IUserRepository users) : ICommandHandler<ImportCatalogIntegrationToolsCommand, bool>
{
    public async ValueTask<bool> Handle(ImportCatalogIntegrationToolsCommand command, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(application, users, token) ||
            !McpToolImport.IsValidSelection(command.Selected) ||
            command.Selected.Any(name => !McpToolImport.IsValidName(name)))
        {
            return false;
        }

        var server = await servers.GetByIdAsync(command.ServerId, token);
        if (server is null || !server.IsActive)
        {
            return false;
        }

        var connection = new McpServerConnectionSettings(server.Endpoint, server.AuthenticationType);
        if (command.ExpectedConnection is not null && command.ExpectedConnection != connection)
        {
            return false;
        }

        var discovery = new DiscoverMcpToolsQuery(
            connection.Endpoint, connection.AuthenticationType, null, command.ExpiresAtUtc)
        {
            Credential = command.Credentials?.Create(connection.AuthenticationType)
        };

        var discovered = await sender.Send(discovery, token);
        return await McpToolImport.SaveAsync(
            server, connection, command.Selected, discovered, servers, remoteTools, tools, unitOfWork, token);
    }
}

using Mediator;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.McpServers.Commands;

public sealed record UpdateMcpConfigurationFieldsCommand(Guid ServerId, string Fields) : ICommand<bool>;

public sealed class UpdateMcpConfigurationFieldsHandler(IMcpServerRepository servers, IUnitOfWork work)
    : ICommandHandler<UpdateMcpConfigurationFieldsCommand, bool>
{
    public async ValueTask<bool> Handle(UpdateMcpConfigurationFieldsCommand command, CancellationToken token)
    {
        try
        {
            return await work.ExecuteAsync(async ct =>
            {
                var server = await servers.GetByIdAsync(command.ServerId, ct);
                if (server is null || !server.IsActive)
                {
                    return false;
                }

                server.SetConfigurationFields(command.Fields);
                return true;
            }, true, _ => false, token);
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}

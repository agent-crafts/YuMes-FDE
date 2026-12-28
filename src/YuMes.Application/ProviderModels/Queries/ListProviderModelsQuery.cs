using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProviderModels.Queries;

public sealed record ListProviderModelsQuery : IQuery<IReadOnlyList<ProviderModelDetails>?>;

public sealed class ListProviderModelsHandler(
    IProviderModelRepository models,
    IUserRepository users,
    IApplicationContext context)
    : IQueryHandler<ListProviderModelsQuery, IReadOnlyList<ProviderModelDetails>?>
{
    public async ValueTask<IReadOnlyList<ProviderModelDetails>?> Handle(
        ListProviderModelsQuery query, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(context, users, token))
        {
            return null;
        }

        var configurations = await models.ListModelsAsync(false, token);
        var agentCounts = await models.CountAgentsUsingModelsAsync(token);

        return configurations.Select(model => ProviderModelDetails.From(model) with
        {
            AgentCount = agentCounts.GetValueOrDefault(model.ModelId)
        }).ToArray();
    }
}

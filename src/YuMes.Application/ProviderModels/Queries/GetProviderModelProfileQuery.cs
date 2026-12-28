using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProviderModels.Queries;

public sealed record GetProviderModelProfileQuery(Guid Id) : IQuery<ProviderModelProfile?>;

public sealed class GetProviderModelProfileHandler(
    IProviderModelRepository models,
    IUserRepository users,
    IApplicationContext context)
    : IQueryHandler<GetProviderModelProfileQuery, ProviderModelProfile?>
{
    public async ValueTask<ProviderModelProfile?> Handle(
        GetProviderModelProfileQuery query, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(context, users, token))
        {
            return null;
        }

        var model = await models.GetByIdAsync(query.Id, token);
        if (model is null)
        {
            return null;
        }

        var agents = await models.ListAgentsUsingModelAsync(model.ModelId, token);
        var projectAgents = await models.ListProjectAgentsUsingModelAsync(model.ModelId, token);
        var isReferenced = await models.IsReferencedAsync(model.ModelId, token);
        return new ProviderModelProfile(ProviderModelDetails.From(model), agents, projectAgents, isReferenced);
    }
}

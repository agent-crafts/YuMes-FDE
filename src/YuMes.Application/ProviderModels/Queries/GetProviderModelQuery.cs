using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProviderModels.Queries;

public sealed record GetProviderModelQuery(Guid Id) : IQuery<ProviderModelDetails?>;

public sealed class GetProviderModelHandler(
    IProviderModelRepository models,
    IUserRepository users,
    IApplicationContext context)
    : IQueryHandler<GetProviderModelQuery, ProviderModelDetails?>
{
    public async ValueTask<ProviderModelDetails?> Handle(GetProviderModelQuery query, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(context, users, token))
        {
            return null;
        }

        var model = await models.GetByIdAsync(query.Id, token);
        return model is null ? null : ProviderModelDetails.From(model);
    }
}

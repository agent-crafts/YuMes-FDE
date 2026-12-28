using Mediator;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProviderModels.Queries;

public sealed record ListAvailableModelsQuery : IQuery<IReadOnlyList<ProviderModelDetails>>;

public sealed class ListAvailableModelsHandler(
    IProviderModelRepository models,
    IUserRepository users,
    IApplicationContext context)
    : IQueryHandler<ListAvailableModelsQuery, IReadOnlyList<ProviderModelDetails>>
{
    public async ValueTask<IReadOnlyList<ProviderModelDetails>> Handle(
        ListAvailableModelsQuery query, CancellationToken token)
    {
        if (context.UserId is not Guid userId || await users.GetByIdAsync(userId, token) is not { IsActive: true })
        {
            return [];
        }

        return (await models.ListModelsAsync(true, token)).Select(ProviderModelDetails.From).ToArray();
    }
}

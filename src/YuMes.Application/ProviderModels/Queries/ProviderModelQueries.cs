using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ProviderModels.Queries;

public sealed record ProviderModelDetails(
    Guid Id, ModelProvider Provider, string ModelId, string DisplayName,
    ModelReasoningEffort[] Efforts, ModelTemperatureSupport TemperatureSupport, bool IsEnabled, int AgentCount = 0)
{
    internal static ProviderModelDetails From(ProviderModel model) =>
        new(model.Id, model.Provider, model.ModelId, model.DisplayName,
            model.GetSupportedEfforts(), model.TemperatureSupport, model.IsEnabled);
}

public sealed record ProviderModelProfile(
    ProviderModelDetails Model,
    IReadOnlyList<ProviderModelAgentSummary> Agents,
    IReadOnlyList<ProviderModelProjectAgentSummary> ProjectAgents);

public sealed record ListProviderModelsQuery : IQuery<IReadOnlyList<ProviderModelDetails>?>;
public sealed record GetProviderModelQuery(Guid Id) : IQuery<ProviderModelDetails?>;
public sealed record GetProviderModelProfileQuery(Guid Id) : IQuery<ProviderModelProfile?>;
public sealed record ListAvailableModelsQuery : IQuery<IReadOnlyList<ProviderModelDetails>>;

public sealed class ProviderModelQueryHandler(
    IProviderModelRepository models, IUserRepository users, IApplicationContext context)
    : IQueryHandler<ListProviderModelsQuery, IReadOnlyList<ProviderModelDetails>?>,
      IQueryHandler<GetProviderModelQuery, ProviderModelDetails?>,
      IQueryHandler<GetProviderModelProfileQuery, ProviderModelProfile?>,
      IQueryHandler<ListAvailableModelsQuery, IReadOnlyList<ProviderModelDetails>>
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

    public async ValueTask<ProviderModelDetails?> Handle(GetProviderModelQuery query, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(context, users, token))
        {
            return null;
        }

        var model = await models.GetByIdAsync(query.Id, token);
        return model is null ? null : ProviderModelDetails.From(model);
    }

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
        return new ProviderModelProfile(ProviderModelDetails.From(model), agents, projectAgents);
    }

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

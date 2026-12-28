using Mediator;
using YuMes.Application.Agents.Helpers;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.ModelConfigurations.Queries;

public sealed record ModelConfigurationDetails(
    Guid Id, ModelProvider Provider, string ModelId, string DisplayName,
    ModelReasoningEffort[] Efforts, ModelTemperatureSupport TemperatureSupport, bool IsEnabled, int AgentCount = 0)
{
    internal static ModelConfigurationDetails From(ModelConfiguration model) =>
        new(model.Id, model.Provider, model.ModelId, model.DisplayName,
            model.GetSupportedEfforts(), model.TemperatureSupport, model.IsEnabled);
}

public sealed record ModelConfigurationProfile(
    ModelConfigurationDetails Model,
    IReadOnlyList<ModelConfigurationAgentSummary> Agents,
    IReadOnlyList<ModelConfigurationProjectAgentSummary> ProjectAgents);

public sealed record ListModelConfigurationsQuery : IQuery<IReadOnlyList<ModelConfigurationDetails>?>;
public sealed record GetModelConfigurationQuery(Guid Id) : IQuery<ModelConfigurationDetails?>;
public sealed record GetModelConfigurationProfileQuery(Guid Id) : IQuery<ModelConfigurationProfile?>;
public sealed record ListAvailableModelsQuery : IQuery<IReadOnlyList<ModelConfigurationDetails>>;

public sealed class ModelConfigurationQueryHandler(
    IModelConfigurationRepository models, IUserRepository users, IApplicationContext context)
    : IQueryHandler<ListModelConfigurationsQuery, IReadOnlyList<ModelConfigurationDetails>?>,
      IQueryHandler<GetModelConfigurationQuery, ModelConfigurationDetails?>,
      IQueryHandler<GetModelConfigurationProfileQuery, ModelConfigurationProfile?>,
      IQueryHandler<ListAvailableModelsQuery, IReadOnlyList<ModelConfigurationDetails>>
{
    public async ValueTask<IReadOnlyList<ModelConfigurationDetails>?> Handle(
        ListModelConfigurationsQuery query, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(context, users, token))
        {
            return null;
        }

        var configurations = await models.ListModelsAsync(false, token);
        var agentCounts = await models.CountAgentsUsingModelsAsync(token);

        return configurations.Select(model => ModelConfigurationDetails.From(model) with
        {
            AgentCount = agentCounts.GetValueOrDefault(model.ModelId)
        }).ToArray();
    }

    public async ValueTask<ModelConfigurationDetails?> Handle(GetModelConfigurationQuery query, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(context, users, token))
        {
            return null;
        }

        var model = await models.GetByIdAsync(query.Id, token);
        return model is null ? null : ModelConfigurationDetails.From(model);
    }

    public async ValueTask<ModelConfigurationProfile?> Handle(
        GetModelConfigurationProfileQuery query, CancellationToken token)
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
        return new ModelConfigurationProfile(ModelConfigurationDetails.From(model), agents, projectAgents);
    }

    public async ValueTask<IReadOnlyList<ModelConfigurationDetails>> Handle(
        ListAvailableModelsQuery query, CancellationToken token)
    {
        if (context.UserId is not Guid userId || await users.GetByIdAsync(userId, token) is not { IsActive: true })
        {
            return [];
        }

        return (await models.ListModelsAsync(true, token)).Select(ModelConfigurationDetails.From).ToArray();
    }
}

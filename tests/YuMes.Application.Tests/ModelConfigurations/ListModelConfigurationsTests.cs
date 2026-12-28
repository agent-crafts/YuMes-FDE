using YuMes.Application.ModelConfigurations.Queries;
using YuMes.Application.Tests.Agents;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.ModelConfigurations;

public sealed class ListModelConfigurationsTests
{
    [Fact]
    public async Task Returns_agent_counts_for_each_model()
    {
        var first = ModelConfiguration.Create(
            ModelProvider.OpenAI, "first", "First", [], ModelTemperatureSupport.Always, true);
        var second = ModelConfiguration.Create(
            ModelProvider.OpenAI, "second", "Second", [], ModelTemperatureSupport.Always, false);
        var models = TestProxy<IModelConfigurationRepository>.Create((method, _) => method.Name switch
        {
            nameof(IModelConfigurationRepository.ListModelsAsync) =>
                Task.FromResult<IReadOnlyList<ModelConfiguration>>([first, second]),
            nameof(IModelConfigurationRepository.CountAgentsUsingModelsAsync) =>
                Task.FromResult<IReadOnlyDictionary<string, int>>(new Dictionary<string, int> { ["first"] = 3 }),
            _ => throw new NotSupportedException(method.Name)
        });
        var owner = User.CreateOwner("owner", "owner@example.com");
        var users = TestProxy<IUserRepository>.Create((method, _) =>
            method.Name == nameof(IUserRepository.GetByIdAsync)
                ? Task.FromResult<User?>(owner)
                : throw new NotSupportedException(method.Name));
        var handler = new ModelConfigurationQueryHandler(models, users, new TestApplicationContext(owner.Id));

        var result = await handler.Handle(new ListModelConfigurationsQuery(), default);

        Assert.NotNull(result);
        Assert.Equal(3, result.Single(model => model.Id == first.Id).AgentCount);
        Assert.Equal(0, result.Single(model => model.Id == second.Id).AgentCount);
    }

    private sealed record TestApplicationContext(Guid? UserId) : IApplicationContext;
}

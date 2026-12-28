using YuMes.Application.ProviderModels.Commands;
using YuMes.Application.Tests.Agents;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.ProviderModels;

public sealed class SaveProviderModelTests
{
    [Fact]
    public async Task New_models_are_enabled()
    {
        var fixture = new Fixture(existing: null);

        var result = await fixture.Handler.Handle(new(
            null, ModelProvider.OpenAI, "model", "Model", [], ModelTemperatureSupport.Always), default);

        Assert.Equal(ProviderModelSaveResult.Saved, result);
        Assert.NotNull(fixture.Added);
        Assert.True(fixture.Added.IsEnabled);
    }

    [Fact]
    public async Task Editing_preserves_availability()
    {
        var model = ProviderModel.Create(
            ModelProvider.OpenAI, "model", "Model", [], ModelTemperatureSupport.Always, false);
        var fixture = new Fixture(model);

        var result = await fixture.Handler.Handle(new(
            model.Id, ModelProvider.OpenAI, "model", "Updated", [], ModelTemperatureSupport.Always), default);

        Assert.Equal(ProviderModelSaveResult.Saved, result);
        Assert.Equal("Updated", model.DisplayName);
        Assert.False(model.IsEnabled);
    }

    private sealed class Fixture
    {
        public ProviderModel? Added { get; private set; }
        public SaveProviderModelHandler Handler { get; }

        public Fixture(ProviderModel? existing)
        {
            var owner = User.CreateOwner("owner", "owner@example.com");
            var users = TestProxy<IUserRepository>.Create((method, _) =>
                method.Name == nameof(IUserRepository.GetByIdAsync)
                    ? Task.FromResult<User?>(owner)
                    : throw new NotSupportedException(method.Name));
            var models = TestProxy<IProviderModelRepository>.Create((method, args) => method.Name switch
            {
                nameof(IProviderModelRepository.FindAsync) => Task.FromResult(existing),
                nameof(IProviderModelRepository.GetByIdAsync) => Task.FromResult(existing),
                nameof(IProviderModelRepository.Add) => Capture((ProviderModel)args![0]!),
                _ => throw new NotSupportedException(method.Name)
            });

            Handler = new SaveProviderModelHandler(
                models, users, new TestApplicationContext(owner.Id), new InlineUnitOfWork());
        }

        private object? Capture(ProviderModel model)
        {
            Added = model;
            return null;
        }
    }

    private sealed record TestApplicationContext(Guid? UserId) : IApplicationContext;

    private sealed class InlineUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken token = default) => Task.FromResult(1);

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            Func<TResult, bool> succeeded,
            Func<PersistenceFailure, TResult> onFailure,
            CancellationToken token = default) =>
            await operation(token);
    }
}

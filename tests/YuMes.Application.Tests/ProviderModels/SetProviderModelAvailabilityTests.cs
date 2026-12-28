using YuMes.Application.ProviderModels.Commands;
using YuMes.Application.Tests.Agents;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.ProviderModels;

public sealed class SetProviderModelAvailabilityTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Owner_can_change_availability(bool enabled)
    {
        var fixture = new Fixture(isOwner: true, initialEnabled: !enabled);

        var result = await fixture.Handler.Handle(new(fixture.Model.Id, enabled, fixture.Model.ModelId), default);

        Assert.Equal(ProviderModelSaveResult.Saved, result);
        Assert.Equal(enabled, fixture.Model.IsEnabled);
    }

    [Fact]
    public async Task Non_owner_cannot_change_availability()
    {
        var fixture = new Fixture(isOwner: false, initialEnabled: true);

        var result = await fixture.Handler.Handle(new(fixture.Model.Id, false, fixture.Model.ModelId), default);

        Assert.Equal(ProviderModelSaveResult.NotFound, result);
        Assert.True(fixture.Model.IsEnabled);
    }

    [Fact]
    public async Task Incorrect_confirmation_does_not_change_availability()
    {
        var fixture = new Fixture(isOwner: true, initialEnabled: true);

        var result = await fixture.Handler.Handle(new(fixture.Model.Id, false, "incorrect"), default);

        Assert.Equal(ProviderModelSaveResult.Invalid, result);
        Assert.True(fixture.Model.IsEnabled);
    }

    [Fact]
    public async Task Missing_model_returns_not_found()
    {
        var fixture = new Fixture(isOwner: true, initialEnabled: true);

        var result = await fixture.Handler.Handle(new(Guid.NewGuid(), false, fixture.Model.ModelId), default);

        Assert.Equal(ProviderModelSaveResult.NotFound, result);
        Assert.True(fixture.Model.IsEnabled);
    }

    private sealed class Fixture
    {
        public ProviderModel Model { get; }
        public SetProviderModelAvailabilityHandler Handler { get; }

        public Fixture(bool isOwner, bool initialEnabled)
        {
            Model = ProviderModel.Create(
                ModelProvider.OpenAI, "model-id", "Model name", [], ModelTemperatureSupport.Always, initialEnabled);
            var user = isOwner
                ? User.CreateOwner("owner", "owner@example.com")
                : User.CreateMember("member", "member@example.com");
            var users = TestProxy<IUserRepository>.Create((method, args) =>
                method.Name == nameof(IUserRepository.GetByIdAsync)
                    ? Task.FromResult<User?>(Equals(args![0], user.Id) ? user : null)
                    : throw new NotSupportedException(method.Name));
            var models = TestProxy<IProviderModelRepository>.Create((method, args) =>
                method.Name == nameof(IProviderModelRepository.GetByIdAsync)
                    ? Task.FromResult<ProviderModel?>(Equals(args![0], Model.Id) ? Model : null)
                    : throw new NotSupportedException(method.Name));

            Handler = new SetProviderModelAvailabilityHandler(
                models, users, new TestApplicationContext(user.Id), new InlineUnitOfWork());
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

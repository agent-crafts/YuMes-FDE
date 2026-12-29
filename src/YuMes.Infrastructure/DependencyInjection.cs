using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;
using YuMes.Infrastructure.Consts;
using YuMes.Infrastructure.Persistence;
using YuMes.Infrastructure.Repositories;
using YuMes.Infrastructure.Security;

namespace YuMes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataProtection();
        services.AddScoped<ISecretProtector, DataProtectionSecretProtector>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAgentRepository, AgentRepository>();
        services.AddScoped<IToolRepository, ToolRepository>();
        services.AddScoped<IProjectAgentToolRepository, ProjectAgentToolRepository>();
        services.AddScoped<IProjectAgentRepository, ProjectAgentRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IMcpServerRepository, McpServerRepository>();
        services.AddScoped<IMcpToolRepository, McpToolRepository>();
        services.AddScoped<IDisciplineRepository, DisciplineRepository>();
        services.AddScoped<IProviderModelRepository, ProviderModelRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectMcpServerRepository, ProjectMcpServerRepository>();
        services.AddScoped<ITeamDirectoryRepository, TeamDirectoryRepository>();
        return services.AddDbContextFactory<YuMesDbContext>(options => options.UseNpgsql(
            configuration.GetConnectionString("YuMes") ?? throw new InvalidOperationException(
                DatabaseConfigurationMessages.ConnectionStringRequired)), ServiceLifetime.Scoped);
    }
}
using Microsoft.Extensions.DependencyInjection;

using YuMes.Agentic.Consts;

namespace YuMes.Agentic.Mcp.Authentication;

/// <summary>Creates the authentication strategy for a credential type.</summary>
internal sealed class McpAuthenticationStrategyFactory(IServiceProvider serviceProvider)
{
    public IMcpAuthenticationStrategy Create(McpCredential credential) =>
        (credential is null ? null : serviceProvider.GetKeyedService<IMcpAuthenticationStrategy>(credential.GetType()))
        ?? throw new UnauthorizedAccessException(McpAuthenticationStrategyFactoryMessages.UnsupportedMCPCredentialType);
}

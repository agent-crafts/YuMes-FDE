using Microsoft.Extensions.Logging;
using YuMes.Agentic.Mcp;
using YuMes.Agentic.Tools;
using YuMes.Application.Consts;
using YuMes.Application.Tools.Native.AgentManagement;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools;

/// <summary>Resolves application-authorized tools and supplies invocation-time authorization callbacks.</summary>
public sealed class AuthorizedToolProvider(
    IToolRepository catalog,
    IEnumerable<IFunctionProvider> nativeTools,
    ILogger<AuthorizedToolProvider> logger)
{
    /// <summary>Returns the tools available to the specified agent and user.</summary>
    public async Task<IReadOnlyList<ToolDefinition>> ResolveAsync(
        Guid agentId, Guid userId, CancellationToken token,
        Func<CancellationToken, Task<bool>>? authorizeExecution = null,
        Guid? projectId = null)
    {
        if (projectId is not Guid scope || scope == Guid.Empty)
        {
            return [];
        }

        var allowed = await catalog.ListAuthorizedForProjectAsync(scope, agentId, userId, token);
        var native = nativeTools.Select(provider => provider is ListEngineeringAgentsTool engineering
                ? engineering.GetDefinition(scope) : provider.GetDefinition())
            .ToDictionary(definition => definition.Name, StringComparer.Ordinal);
        var result = new List<ToolDefinition>(allowed.Count);

        // Serialize authorization reads on the scoped EF context.
        var gate = new SemaphoreSlim(1, 1);

        foreach (var entry in allowed)
        {
            if (entry.ProjectId != scope)
            {
                logger.LogWarning("Authorized tool {ToolId} was returned for a different or missing project scope.", entry.Id);
                continue;
            }

            var definition = ResolveDefinition(entry, native, scope, out var reason);
            if (definition is null)
            {
                logger.LogWarning(
                    "Authorized tool {ToolId} ({ToolName}, {ToolType}) could not be resolved: {Reason}",
                    entry.Id,
                    entry.Name,
                    entry.Type,
                    reason);
                continue;
            }

            result.Add(definition with
            {
                Authorize = ct => AuthorizeAsync(entry, agentId, userId, gate, authorizeExecution, ct, scope)
            });
        }

        return result.AsReadOnly();
    }

    private static ToolDefinition? ResolveDefinition(
        AuthorizedTool entry,
        IReadOnlyDictionary<string, FunctionDefinition> native,
        Guid projectId,
        out string? reason)
    {
        reason = null;

        if (entry.Type == ToolType.Native)
        {
            if (native.TryGetValue(entry.Name, out var definition))
            {
                return definition;
            }

            reason = AuthorizedToolProviderMessages.NoNativeImplementationRegistered;
            return null;
        }

        if (entry.Type != ToolType.Mcp)
        {
            reason = AuthorizedToolProviderMessages.ToolTypeUnsupported;
            return null;
        }

        if (string.IsNullOrWhiteSpace(entry.Endpoint))
        {
            reason = AuthorizedToolProviderMessages.MCPEndpointMissing;
            return null;
        }

        if (!Uri.TryCreate(entry.Endpoint, UriKind.Absolute, out var endpoint))
            throw new InvalidOperationException(AuthorizedToolProviderMessages.MCPEndpointMalformed);

        McpConnectionOptions connection;
        try
        {
            connection = new McpConnectionOptions(endpoint);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException(AuthorizedToolProviderMessages.MCPEndpointViolatesConnectionSecurity);
        }

        if (string.IsNullOrWhiteSpace(entry.RemoteName))
        {
            reason = AuthorizedToolProviderMessages.MCPRemoteToolNameMissing;
            return null;
        }

        if (entry.ServerId is not Guid serverId || serverId == Guid.Empty)
        {
            reason = AuthorizedToolProviderMessages.MCPServerIdentifierMissingInvalid;
            return null;
        }

        if (entry.AuthenticationType is not (
            McpAuthenticationType.None
            or McpAuthenticationType.BearerToken
            or McpAuthenticationType.Basic
            or McpAuthenticationType.ApiKey))
        {
            reason = AuthorizedToolProviderMessages.MCPAuthenticationTypeUnsupported;
            return null;
        }

        var credentialReference = entry.AuthenticationType == McpAuthenticationType.None
            ? null
            : $"{projectId:D}:{serverId:D}";

        if (credentialReference is not null)
        {
            connection = new McpConnectionOptions(endpoint, credentialReference);
        }

        return new McpToolDefinition(
            entry.Name,
            entry.RemoteName,
            entry.Description,
            connection);
    }

    private async Task<bool> AuthorizeAsync(
        AuthorizedTool entry,
        Guid agentId,
        Guid userId,
        SemaphoreSlim gate,
        Func<CancellationToken, Task<bool>>? authorizeExecution,
        CancellationToken token,
        Guid projectId)
    {
        await gate.WaitAsync(token);
        try
        {
            if (authorizeExecution is not null && !await authorizeExecution(token))
            {
                return false;
            }

            return await catalog.IsAuthorizedForProjectAsync(projectId, entry, agentId, userId, token);
        }
        finally
        {
            gate.Release();
        }
    }
}

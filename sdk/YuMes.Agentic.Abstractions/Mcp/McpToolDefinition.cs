using YuMes.Agentic.Tools;

namespace YuMes.Agentic.Mcp;

/// <summary>Defines a remote MCP tool that an agent can invoke. An authorization callback is required.</summary>
/// <param name="Name">Model-facing tool identifier; runtime may disambiguate collisions.</param>
/// <param name="RemoteName">Exact tool name advertised by the remote server.</param>
/// <param name="Description">Description of the tool's purpose.</param>
/// <param name="Connection">Trusted MCP server connection configuration.</param>
public sealed record McpToolDefinition(
    string Name,
    string RemoteName,
    string Description,
    McpConnectionOptions Connection) : ToolDefinition(Name, Description)
{
    /// <summary>
    /// Supplies trusted string arguments at invocation time. Matching model arguments are overwritten.
    /// The runtime rejects keys absent from the remote tool's string properties.
    /// </summary>
    public Func<CancellationToken, Task<IReadOnlyDictionary<string, string>>>? GetConfiguredArguments { get; init; }

    /// <summary>Defines authorization rules for tool invocation arguments.</summary>
    public Func<IReadOnlyDictionary<string, object?>, bool>? AuthorizeArguments { get; init; }
}

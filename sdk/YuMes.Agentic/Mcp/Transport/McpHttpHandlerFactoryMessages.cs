namespace YuMes.Agentic.Mcp.Transport;

internal static class McpHttpHandlerFactoryMessages
{
    public const string NonPublicMCPAddressesProhibited = "Non-public MCP addresses are prohibited.";
    public const string HTTPSOutboundConnectionsOnPort = "Only HTTPS outbound connections on port 443 are permitted.";
    public const string MCPHostMustResolveExclusively = "MCP host must resolve exclusively to public addresses.";
    public const string CouldNotConnectMCPHost = "Could not connect to MCP host.";
}

namespace YuMes.Web.Consts;

internal static class PlaygroundFailureMessages
{
    public const string PolicyStopped = "Agent execution was stopped by an execution policy.";
    public const string ToolResolutionFailed = "Tool resolution failed. Check tool availability and MCP connectivity.";
    public const string ModelSetupFailed = "Model setup failed. Check model configuration.";
    public const string AgentSetupFailed = "Agent setup failed. Check agent and middleware configuration.";
    public const string AgentExecutionFailed = "Agent execution failed. Check model access and tool execution logs.";
    public const string CleanupFailed = "Execution resource cleanup failed.";
    public const string ExecutionFailed = "Execution failed. Check application logs.";
    public static string WithReference(string error, string reference) => $"{error} Reference: {reference}";
}

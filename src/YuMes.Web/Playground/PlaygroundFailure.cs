using YuMes.Agentic.Core;
using YuMes.Web.Consts;

namespace YuMes.Web.Playground;

internal sealed record PlaygroundFailure(string Error, string Stage, string Reference)
{
    public static PlaygroundFailure Create(
        Exception exception,
        Guid agentId,
        string reference,
        bool isDevelopment,
        ILogger logger)
    {
        var stage = (exception.Data["YuMes.ExecutionStage"] as string) switch
        {
            "ToolResolution" => "ToolResolution",
            "ModelSetup" => "ModelSetup",
            "AgentSetup" => "AgentSetup",
            "AgentExecution" => "AgentExecution",
            "ResourceCleanup" => "ResourceCleanup",
            _ => "Application"
        };
        var error = exception is AgentExecutionAbortedException
            ? PlaygroundFailureMessages.PolicyStopped
            : stage switch
        {
            "ToolResolution" => PlaygroundFailureMessages.ToolResolutionFailed,
            "ModelSetup" => PlaygroundFailureMessages.ModelSetupFailed,
            "AgentSetup" => PlaygroundFailureMessages.AgentSetupFailed,
            "AgentExecution" => PlaygroundFailureMessages.AgentExecutionFailed,
            "ResourceCleanup" => PlaygroundFailureMessages.CleanupFailed,
            _ => PlaygroundFailureMessages.ExecutionFailed
        };

        if (isDevelopment)
        {
            logger.LogError(
                exception,
                "Playground failed at {Stage} for agent {AgentId}. Reference: {Reference}",
                stage,
                agentId,
                reference);
        }
        else
        {
            logger.LogError(
                "Playground failed at {Stage} for agent {AgentId}. Exception type: {ExceptionType}. Reference: {Reference}",
                stage,
                agentId,
                exception.GetType().FullName,
                reference);
        }

        return new(PlaygroundFailureMessages.WithReference(error, reference), stage, reference);
    }
}

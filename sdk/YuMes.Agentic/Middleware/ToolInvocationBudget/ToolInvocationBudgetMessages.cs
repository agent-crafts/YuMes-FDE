namespace YuMes.Agentic.Middleware.ToolInvocationBudget;

internal static class ToolInvocationBudgetMessages
{
    public static string Exceeded(int limit) => $"Agent tool invocation budget exceeded ({limit} calls maximum).";
}

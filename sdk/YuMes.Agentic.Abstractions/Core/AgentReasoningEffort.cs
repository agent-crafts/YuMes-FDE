namespace YuMes.Agentic.Core;

/// <summary>Requested reasoning effort. Provider support varies by model.</summary>
public enum AgentReasoningEffort
{
    /// <summary>No reasoning, where supported.</summary>
    None,
    /// <summary>Low reasoning effort.</summary>
    Low,
    /// <summary>Balanced reasoning effort.</summary>
    Medium,
    /// <summary>High reasoning effort.</summary>
    High,
    /// <summary>Extra high reasoning effort.</summary>
    ExtraHigh
}

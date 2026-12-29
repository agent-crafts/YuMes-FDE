namespace YuMes.Web.Consts;

internal static class AgentControllerMessages
{
    public const string ActionOutsideScope = "This action is not available in the current agent profile scope.";
    public const string AssignmentsChanged = "Assignments changed concurrently. Reload and retry.";
    public const string ToolDisabledAgentSelectedProject = "Tool disabled for this agent in the selected project.";
    public const string ToolEnabledAgentSelectedProject = "Tool enabled for this agent in the selected project.";
    public const string ToolAvailabilityCouldNotUpdated = "Tool availability could not be updated. Check the integration and retry.";
    public const string ToolAssignmentsSaved = "Tool assignments saved.";
    public const string SelectValidRegisteredTools = "Select valid registered tools.";
    public const string ToolAssignmentRemoved = "Tool assignment removed.";
    public const string VersionUnavailableLacksConfiguredModel = "This version is unavailable or lacks a configured model.";
    public const string VersionChangedStartNewChat = "The version changed. Start a new chat.";
    public const string InvalidPromptConversationHistory = "Invalid prompt or conversation history.";
    public const string ExecutionTimedOut = "Execution timed out.";
    public const string AgentMustEnabledSelectedProject = "The agent must be enabled in the selected project and have a configured active version or selected draft.";
    public const string SelectedVersionChangedStartNew = "The selected version changed. Start a new chat.";
    public const string SelectedProjectChangedReopenPlayground = "The selected project changed. Reopen Playground and start a new chat.";
    public const string PublishedAgentsRunThroughSaved = "Published agents run through saved conversations. Reopen Playground.";
    public const string InvalidPromptConversationHistoryStart = "Invalid prompt or conversation history. Start a new chat if the history limit was reached.";
    public const string ConversationsNotAvailable = "Conversations are not available.";
    public const string AgentMustEnabledSelectedProject2 = "The agent must be enabled in the selected project and have a configured active version.";
    public const string ConversationAlreadyUsesLatestVersion = "This conversation already uses the latest version.";
    public const string ConversationCouldNotUpgradedReopen = "The conversation could not be upgraded. Reopen Playground and try again.";
    public const string CursorMustPositiveMessageSequence = "The 'before' cursor must be a positive message sequence.";
    public const string ResponseStillBeingGeneratedConversation = "A response is still being generated for this conversation. Wait for it to finish.";
    public const string ConversationChangedWhileResponseWas = "The conversation changed while the response was generated. Nothing was saved. Reload it and try again.";
    public const string AgentVersionConversationNotAvailable = "The agent version for this conversation is not available.";
    public const string AgentReturnedNoUsableResponse = "The agent returned no usable response. Nothing was saved.";
    public const string InvalidPrompt = "Invalid prompt.";
    public const string ExecutionTimedOutNothingWas = "Execution timed out. Nothing was saved.";
    public const string AgentAdded = "Agent added.";
    public const string AgentUpdated = "Agent updated.";
    public const string AgentAvailabilityUpdatedProject = "Agent availability updated for this project.";
    public const string DraftSaved = "Draft saved.";
    public const string SelectEnabledModelSupportedSettings = "Select an enabled model and supported settings.";
    public const string VersionActivated = "Version activated.";
    public const string AgentDeleted = "Agent deleted.";
    public const string AgentNameAlreadyExists = "An agent with this name already exists.";
    public const string ConfiguredDraftsArchivedVersionsActivated = "Only configured drafts and archived versions can be activated on a live catalog agent. Published versions cannot be edited.";
    public const string AgentChangedSinceItWas = "This agent changed since it was loaded. Reload and try again.";
}

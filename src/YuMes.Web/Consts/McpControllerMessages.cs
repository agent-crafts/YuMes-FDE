namespace YuMes.Web.Consts;

internal static class McpControllerMessages
{
    public const string ToolsImported = "Tools imported.";
    public const string IntegrationAdded = "Integration added.";
    public const string UnableAddIntegrationCheckName = "Unable to add integration. Check the name, HTTPS endpoint, authentication type, brand icon and at least one valid project configuration field. The endpoint may already be registered.";
    public const string DiscoveryFailedCheckThatIntegration = "Discovery failed. Check that the integration endpoint is reachable over public HTTPS (port 443) and supports Streamable HTTP.";
    public const string ImportFailedDiscoverAgainCheck = "Import failed. Discover again and check for duplicate integrations or invalid metadata.";
    public const string IntegrationUpdated = "Integration updated.";
    public const string RemoveImportedToolsChangingEndpoint = "Remove imported tools before changing the endpoint.";
    public const string EndpointAlreadyRegistered = "This endpoint is already registered.";
    public const string IntegrationChangedConcurrentlyReviewSettings = "Integration changed concurrently. Review the settings and try again.";
    public const string CheckNameEndpointAuthenticationIcon = "Check the name, endpoint, authentication, icon and configuration fields.";
    public const string DiscoveryFailedCheckCredentialsConnection = "Discovery failed. Check the credentials and connection, then retry.";
    public const string ImportFailedDiscoverAgainRetry = "Import failed. Discover again and retry.";
    public const string UnableDeleteToolCheckExact = "Unable to delete tool. Check the exact name and try again.";
    public const string AddValidProjectCredentialsEnabling = "Add valid project credentials before enabling this integration.";
    public const string CompleteRequiredProjectConfigurationFields = "Complete the required project configuration fields before enabling this integration.";
    public const string IntegrationNameMustMatchExactly = "The integration name must match exactly.";
    public const string UnableUpdateIntegrationAvailability = "Unable to update integration availability.";
    public const string IntegrationDisabled = "Integration disabled.";
    public const string IntegrationEnabled = "Integration enabled.";
    public const string AgentsUseIntegrationSTools = "Agents use this integration’s tools, so it cannot be deleted.";
    public const string UnableDeleteIntegration = "Unable to delete integration.";
    public const string IntegrationDeleted = "Integration deleted.";
}

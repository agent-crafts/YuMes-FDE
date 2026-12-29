namespace YuMes.Domain.Consts;

internal static class ProjectMessages
{
    public const string Required = "Project is required.";
    public const string InactiveUpdate = "An inactive project cannot be updated.";
    public const string UserIdRequired = "A user identifier is required.";
    public const string AgentRequired = "Agent is required.";
    public const string ProjectVersionsAlreadyExist = "Project versions already exist.";
    public const string ActiveVersionAssignedCatalogAgent = "An active version of the assigned catalog agent is required.";
    public const string InitializeProjectVersionFirst = "Initialize the project version first.";
    public const string VersionDoesNotBelongProject = "Version does not belong to this project agent.";
    public const string ConfiguredDraftArchivedVersionProject = "Only a configured draft or archived version of this project agent can be activated.";
    public const string IntegrationRequired = "Integration is required.";
    public const string CredentialHasExpired = "Credential has expired.";
    public const string ProvideValidConfigurationValuesObject = "Provide a valid configuration values object.";
    public const string ConfigurationValuesMustContainUnique = "Configuration values must contain unique names and string values.";
    public const string InvalidConfigurationValuesJSON = "Invalid configuration values JSON.";
    public const string ProjectIdentifierRequired = "A project identifier is required.";
    public const string ProjectRoleRequired = "Project roles must be User or ProjectManager.";
}

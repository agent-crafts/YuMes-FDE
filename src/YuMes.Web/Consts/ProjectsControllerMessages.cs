namespace YuMes.Web.Consts;

internal static class ProjectsControllerMessages
{
    public const string ProjectCreatedSuccessfully = "Project created successfully.";
    public const string ProjectDeletedSuccessfully = "Project deleted successfully.";
    public const string MemberAssigned = "Member assigned.";
    public const string MembersAssigned = "Members assigned.";
    public const string ProjectRoleUpdated = "Project role updated.";
    public const string MemberRemoved = "Member removed.";
    public const string ProjectUpdatedSuccessfully = "Project updated successfully.";
    public const string EnterValidProjectDetailsHTTPS = "Enter valid project details and an HTTPS logo URL.";
    public const string InvalidProjectDetails = "Invalid project details.";
    public const string ProjectNotFound = "Project not found.";
    public const string UserNotFound = "User not found.";
    public const string InactiveUsersAssigned = "Inactive users cannot be assigned.";
    public const string UserAlreadyAssigned = "User is already assigned.";
    public const string SelectUserProjectManager = "Select User or Project Manager.";
    public const string AssignAnotherProjectManagerRemoving = "Assign another project manager before removing or changing this one.";
    public const string UserNotAssigned = "User is not assigned.";
    public const string ProjectNameAlreadyExists = "Project name already exists.";
    public const string ProjectChangedReloadTryAgain = "The project changed. Reload and try again.";
    public static string PartialAssignment(int saved, int total) =>
        $"{saved} of {total} members assigned. Reload and retry the remaining accounts.";
}

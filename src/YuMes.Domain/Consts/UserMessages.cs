namespace YuMes.Domain.Consts;

internal static class UserMessages
{
    public const string GoogleSubjectContainWhitespace = "A Google subject cannot contain whitespace.";
    public const string UpdateUserFromSuppliedGoogle = "Cannot update this user from the supplied Google identity.";
    public const string WorkspaceOwnerDeactivated = "The workspace owner cannot be deactivated.";
    public const string ExpectedEmailAddressNotDisplay = "Expected an email address, not a display name or address list.";
}

using System.Text.Json;

namespace YuMes.Domain.Services;

/// <summary>Suggested editable project fields for an integration brand.</summary>
public static class McpConfigurationDefaults
{
    public static IReadOnlyDictionary<string, McpConfigurationField> ForBrand(string brand)
    {
        var (key, label, placeholder) = brand switch
        {
            "github" or "gitlab" or "bitbucket" => ("repository", "Repository", "owner/repo"),
            "jira" => ("projectKey", "Project key", "PROJ"),
            "confluence" => ("spaceKey", "Space key", "TEAM"),
            "linear" => ("teamId", "Team ID", "Team identifier"),
            "slack" or "discord" => ("channelId", "Channel ID", "Channel identifier"),
            "notion" => ("pageId", "Page ID", "Page identifier"),
            "googledrive" => ("folderId", "Folder ID", "Folder identifier"),
            "figma" => ("fileKey", "File key", "Figma file key"),
            _ => ("projectId", "Project ID", "Project identifier")
        };

        return new Dictionary<string, McpConfigurationField>(StringComparer.Ordinal)
        {
            [key] = new(label, placeholder)
        };
    }

    public static string ForBrandJson(string brand) => JsonSerializer.Serialize(ForBrand(brand));
}

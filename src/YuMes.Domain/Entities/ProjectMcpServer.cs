using System.Text.Json;

using YuMes.Domain.Consts;


namespace YuMes.Domain.Entities;

/// <summary>Non-secret integration configuration values and activation for one project.</summary>
public sealed class ProjectMcpServer : Base
{
    public const int ConfigurationValuesLimit = 8000;

    private ProjectMcpServer(Guid projectId, Guid mcpServerId, bool isEnabled, string configurationValues)
    {
        ProjectId = projectId != Guid.Empty ? projectId : throw new ArgumentException(ProjectMessages.Required);
        McpServerId = mcpServerId != Guid.Empty ? mcpServerId : throw new ArgumentException("Integration is required.");
        Update(isEnabled, configurationValues);
    }

    public Guid ProjectId { get; private set; }
    public Guid McpServerId { get; private set; }
    public bool IsEnabled { get; private set; }
    public string ConfigurationValues { get; private set; } = "{}";
    public string? ProtectedCredential { get; private set; }
    public DateTimeOffset? ExpiresAtUtc { get; private set; }

    public void ConfigureCredential(string protectedCredential, DateTimeOffset? expiresAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(protectedCredential);
        if (expiresAtUtc <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Credential has expired.", nameof(expiresAtUtc));
        ProtectedCredential = protectedCredential;
        ExpiresAtUtc = expiresAtUtc?.ToUniversalTime();
        MarkUpdated();
    }

    public void RemoveCredential()
    {
        ProtectedCredential = null;
        ExpiresAtUtc = null;
        MarkUpdated();
    }

    public static ProjectMcpServer Create(Guid projectId, Guid mcpServerId, bool isEnabled, string configurationValues) =>
        new(projectId, mcpServerId, isEnabled, configurationValues);

    public void Update(bool isEnabled, string configurationValues)
    {
        if (string.IsNullOrWhiteSpace(configurationValues) || configurationValues.Length > ConfigurationValuesLimit)
            throw new ArgumentException("Provide a valid configuration values object.", nameof(configurationValues));
        try
        {
            using var document = JsonDocument.Parse(configurationValues, new JsonDocumentOptions { MaxDepth = 4 });
            if (document.RootElement.ValueKind != JsonValueKind.Object ||
                document.RootElement.EnumerateObject().Any(p => p.Value.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(p.Name)) ||
                document.RootElement.EnumerateObject().Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() !=
                document.RootElement.EnumerateObject().Count())
                throw new ArgumentException("Configuration values must contain unique names and string values.", nameof(configurationValues));
        }
        catch (JsonException ex) { throw new ArgumentException("Invalid configuration values JSON.", nameof(configurationValues), ex); }

        IsEnabled = isEnabled;
        ConfigurationValues = configurationValues.Trim();
        MarkUpdated();
    }
}

using System.Text.Json;
using System.Text.RegularExpressions;

namespace YuMes.Domain.Services;

/// <summary>Validates non-secret, required project configuration fields for an MCP integration.</summary>
public static partial class McpConfigurationFields
{
    public static bool TryParse(string? json, out IReadOnlyDictionary<string, string> fields)
    {
        fields = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(json) || json.Length > 8000)
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return false;
            }

            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (result.Count >= 20 || !FieldKey().IsMatch(property.Name) ||
                    property.Value.ValueKind != JsonValueKind.String)
                {
                    return false;
                }

                var label = property.Value.GetString()?.Trim();
                if (string.IsNullOrWhiteSpace(label) || label.Length > 100 || !result.TryAdd(property.Name, label))
                {
                    return false;
                }
            }

            fields = result;
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static bool ValidValues(string fieldsJson, string? valuesJson)
    {
        if (!TryParse(fieldsJson, out var fields))
        {
            return false;
        }

        if (fields.Count == 0)
        {
            return true;
        }

        try
        {
            using var document = JsonDocument.Parse(valuesJson ?? "");
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return false;
            }

            var values = document.RootElement.EnumerateObject().ToArray();
            return values.Length == fields.Count &&
                values.Select(value => value.Name).Distinct(StringComparer.Ordinal).Count() == fields.Count &&
                values.All(value => fields.ContainsKey(value.Name) && value.Value.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(value.Value.GetString()) && value.Value.GetString()!.Length <= 500);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static IReadOnlyDictionary<string, string> ReadValues(string? json)
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json ?? "{}") ??
                new Dictionary<string, string>();
        }
        catch (JsonException)
        {
            return new Dictionary<string, string>();
        }
    }

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9_]{0,63}$", RegexOptions.CultureInvariant)]
    private static partial Regex FieldKey();
}

namespace YuMes.Domain.Entities;

internal static class AgentVersionMessages
{
    public const string DraftRequired = "Only drafts can be edited.";
    public const string ModelControlCharacters = "Model identifiers cannot contain control characters.";
    public const string ModelRequired = "Enter a model identifier.";
    public const string TemperatureRange = "Use 0 to 1 with at most two decimal places.";
}

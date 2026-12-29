using System.ComponentModel.DataAnnotations;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Web.Consts;

namespace YuMes.Web.ViewModels.Agents;

public sealed class AgentForm
{
    [Required, Display(Name = "Discipline")]
    public Guid? DisciplineId { get; set; }

    [Required, StringLength(Agent.NameLimit), RegularExpression(@"[^\x00]*")]
    public string Name { get; set; } = "";


    [StringLength(Agent.DescriptionLimit), RegularExpression(@"[^\x00]*")]
    public string? Description { get; set; }

}

public sealed class DraftForm : IValidatableObject
{
    [Required, StringLength(AgentVersion.InstructionsLimit), RegularExpression(@"[^\x00]*")]
    public string Instructions { get; set; } = "";

    [Required, StringLength(AgentVersion.ModelLimit), RegularExpression(@"[^\x00]*")]
    public string Model { get; set; } = "";

    public ModelReasoningEffort? ReasoningEffort { get; set; }

    [Range(typeof(decimal), "0", "1")]
    public decimal? Temperature { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.Equals(Model?.Trim(), AgentVersion.UnconfiguredModel, StringComparison.OrdinalIgnoreCase))
            yield return new(AgentFormMessages.ModelRequired, [nameof(Model)]);
        if (Temperature is decimal value && decimal.Round(value, 2) != value)
            yield return new(AgentFormMessages.TemperaturePrecision, [nameof(Temperature)]);
    }
}
using System.ComponentModel.DataAnnotations;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Web.ViewModels.ModelConfigurations;

public sealed class ModelConfigurationForm : IValidatableObject
{
    public Guid? Id { get; set; }
    public ModelProvider Provider { get; set; } = ModelProvider.OpenAI;

    [Required, StringLength(AgentVersion.ModelLimit)]
    [Display(Name = "Model ID")]
    public string ModelId { get; set; } = "";

    [Required, StringLength(ModelConfiguration.NameLimit)]
    [Display(Name = "Display name")]
    public string DisplayName { get; set; } = "";

    public ModelReasoningEffort[] Efforts { get; set; } = [];
    public ModelTemperatureSupport TemperatureSupport { get; set; }
    public bool IsEnabled { get; set; } = true;
    public bool ReturnToProfile { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Enum.IsDefined(Provider) || !Enum.IsDefined(TemperatureSupport) ||
            Efforts.Any(effort => !Enum.IsDefined(effort)))
        {
            yield return new("Select valid model capabilities.");
        }

        if (TemperatureSupport == ModelTemperatureSupport.WhenReasoningNone &&
            !Efforts.Contains(ModelReasoningEffort.None))
        {
            yield return new("Select None as a supported effort to allow temperature in this mode.",
                [nameof(TemperatureSupport)]);
        }
    }
}

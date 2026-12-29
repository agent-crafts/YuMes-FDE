using System.ComponentModel.DataAnnotations;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Web.Consts;

namespace YuMes.Web.ViewModels.ProviderModels;

public sealed class ProviderModelForm : IValidatableObject
{
    public Guid? Id { get; set; }
    public ModelProvider Provider { get; set; } = ModelProvider.OpenAI;

    [Required, StringLength(AgentVersion.ModelLimit)]
    [Display(Name = "Model ID")]
    public string ModelId { get; set; } = "";

    [Required, StringLength(ProviderModel.NameLimit)]
    [Display(Name = "Display name")]
    public string DisplayName { get; set; } = "";

    public ModelReasoningEffort[] Efforts { get; set; } = [];
    public ModelTemperatureSupport TemperatureSupport { get; set; }
    public bool ReturnToProfile { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Enum.IsDefined(Provider) || !Enum.IsDefined(TemperatureSupport) ||
            Efforts.Any(effort => !Enum.IsDefined(effort)))
        {
            yield return new(ProviderModelFormMessages.CapabilitiesRequired);
        }

        if (TemperatureSupport == ModelTemperatureSupport.WhenReasoningNone &&
            !Efforts.Contains(ModelReasoningEffort.None))
        {
            yield return new(ProviderModelFormMessages.NoneEffortRequired,
                [nameof(TemperatureSupport)]);
        }
    }
}

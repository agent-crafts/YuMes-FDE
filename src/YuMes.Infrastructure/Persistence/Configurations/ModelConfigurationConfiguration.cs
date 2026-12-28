using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YuMes.Domain.Entities;

namespace YuMes.Infrastructure.Persistence.Configurations;

internal sealed class ModelConfigurationConfiguration : BaseEntityConfiguration<ModelConfiguration>
{
    public override void Configure(EntityTypeBuilder<ModelConfiguration> builder)
    {
        base.Configure(builder);
        builder.ToTable("model_configurations", table =>
        {
            table.HasCheckConstraint("ck_model_configurations_provider", "provider IN (0)");
            table.HasCheckConstraint("ck_model_configurations_efforts", "supported_efforts BETWEEN 0 AND 31");
            table.HasCheckConstraint("ck_model_configurations_temperature", "temperature_support IN (0,1,2)");
            table.HasCheckConstraint("ck_model_configurations_none", "temperature_support <> 2 OR (supported_efforts & 1) = 1");
        });
        builder.HasKey(model => model.Id).HasName("pk_model_configurations");
        builder.Property(model => model.Provider).HasColumnName("provider").HasConversion<int>();
        builder.Property(model => model.ModelId).HasColumnName("model_id").HasMaxLength(AgentVersion.ModelLimit).IsRequired();
        builder.Property(model => model.DisplayName).HasColumnName("display_name").HasMaxLength(ModelConfiguration.NameLimit).IsRequired();
        builder.Property(model => model.SupportedEfforts).HasColumnName("supported_efforts");
        builder.Property(model => model.TemperatureSupport).HasColumnName("temperature_support").HasConversion<int>();
        builder.Property(model => model.IsEnabled).HasColumnName("is_enabled");
        builder.Property(model => model.IsActive).HasColumnName("is_active").IsConcurrencyToken();
        builder.HasQueryFilter(model => model.IsActive);
        builder.HasIndex(model => new { model.Provider, model.ModelId }).IsUnique()
            .HasDatabaseName("ux_model_configurations_provider_model").HasFilter("is_active");
    }
}

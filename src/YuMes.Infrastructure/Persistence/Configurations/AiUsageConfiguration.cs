using Microsoft.EntityFrameworkCore;
using YuMes.Domain.AiUsage;
using YuMes.Domain.Entities;

namespace YuMes.Infrastructure.Persistence.Configurations;

internal static class AiUsageConfiguration
{
    public static void Apply(ModelBuilder model)
    {
        var policy = model.Entity<AiUsagePolicy>();
        policy.ToTable("ai_usage_policies", table =>
            table.HasCheckConstraint("ck_ai_usage_policies_limit", "daily_limit >= 0 AND daily_limit <= 10000"));
        policy.HasKey(p => p.UserId).HasName("pk_ai_usage_policies");
        policy.Property(p => p.UserId).HasColumnName("user_id").ValueGeneratedNever();
        policy.Property(p => p.DailyLimit).HasColumnName("daily_limit");
        policy.Property(p => p.Enabled).HasColumnName("enabled");
        policy.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_ai_usage_policies_users");

        var entry = model.Entity<AiUsageEntry>();
        entry.ToTable("ai_usage_entries");
        entry.HasKey(e => e.Id).HasName("pk_ai_usage_entries");
        entry.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
        entry.Property(e => e.UserId).HasColumnName("user_id");
        entry.Property(e => e.UsageDate).HasColumnName("usage_date");
        entry.HasIndex(e => new { e.UserId, e.UsageDate }).HasDatabaseName("ix_ai_usage_entries_user_date");
        entry.HasOne<User>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_ai_usage_entries_users");
    }
}

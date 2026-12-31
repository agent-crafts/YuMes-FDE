using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuMes.Infrastructure.Migrations;

public partial class AddAiUsage : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ai_usage_policies",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                daily_limit = table.Column<int>(type: "integer", nullable: false),
                enabled = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_ai_usage_policies", x => x.user_id);
                table.CheckConstraint("ck_ai_usage_policies_limit", "daily_limit >= 0 AND daily_limit <= 10000");
                table.ForeignKey("fk_ai_usage_policies_users", x => x.user_id, "users", "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ai_usage_entries",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                usage_date = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_ai_usage_entries", x => x.id);
                table.ForeignKey("fk_ai_usage_entries_users", x => x.user_id, "users", "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("ix_ai_usage_entries_user_date", "ai_usage_entries",
            new[] { "user_id", "usage_date" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("ai_usage_entries");
        migrationBuilder.DropTable("ai_usage_policies");
    }
}

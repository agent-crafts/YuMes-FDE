using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuMes.Infrastructure.Migrations;

public partial class addModelConfigurations : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "model_configurations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                display_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                model_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                provider = table.Column<int>(type: "integer", nullable: false),
                supported_efforts = table.Column<int>(type: "integer", nullable: false),
                temperature_support = table.Column<int>(type: "integer", nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_model_configurations", x => x.id);
                table.CheckConstraint("ck_model_configurations_efforts", "supported_efforts BETWEEN 0 AND 31");
                table.CheckConstraint("ck_model_configurations_none", "temperature_support <> 2 OR (supported_efforts & 1) = 1");
                table.CheckConstraint("ck_model_configurations_provider", "provider IN (0)");
                table.CheckConstraint("ck_model_configurations_temperature", "temperature_support IN (0,1,2)");
            });

        migrationBuilder.CreateIndex(
            name: "ux_model_configurations_provider_model",
            table: "model_configurations",
            columns: new[] { "provider", "model_id" },
            unique: true,
            filter: "is_active");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "model_configurations");
    }
}

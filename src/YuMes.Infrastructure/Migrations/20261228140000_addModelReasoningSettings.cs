using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuMes.Infrastructure.Migrations;

public partial class addModelReasoningSettings : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "temperature", table: "agent_versions", type: "numeric(3,2)", precision: 3, scale: 2,
            nullable: true, oldClrType: typeof(decimal), oldType: "numeric(3,2)", oldPrecision: 3, oldScale: 2);
        migrationBuilder.AddColumn<int>(
            name: "reasoning_effort", table: "agent_versions", type: "integer", nullable: true);
        migrationBuilder.AddCheckConstraint(
            name: "ck_agent_versions_reasoning_effort", table: "agent_versions", sql: "reasoning_effort IN (0,1,2,3,4)");

        migrationBuilder.AlterColumn<decimal>(
            name: "temperature", table: "project_agent_versions", type: "numeric(3,2)", precision: 3, scale: 2,
            nullable: true, oldClrType: typeof(decimal), oldType: "numeric(3,2)", oldPrecision: 3, oldScale: 2);
        migrationBuilder.AddColumn<int>(
            name: "reasoning_effort", table: "project_agent_versions", type: "integer", nullable: true);
        migrationBuilder.AddCheckConstraint(
            name: "ck_project_agent_versions_reasoning_effort", table: "project_agent_versions", sql: "reasoning_effort IN (0,1,2,3,4)");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(name: "ck_agent_versions_reasoning_effort", table: "agent_versions");
        migrationBuilder.DropColumn(name: "reasoning_effort", table: "agent_versions");
        migrationBuilder.AlterColumn<decimal>(
            name: "temperature", table: "agent_versions", type: "numeric(3,2)", precision: 3, scale: 2,
            nullable: false, defaultValue: 0.20m, oldClrType: typeof(decimal), oldType: "numeric(3,2)",
            oldPrecision: 3, oldScale: 2, oldNullable: true);

        migrationBuilder.DropCheckConstraint(name: "ck_project_agent_versions_reasoning_effort", table: "project_agent_versions");
        migrationBuilder.DropColumn(name: "reasoning_effort", table: "project_agent_versions");
        migrationBuilder.AlterColumn<decimal>(
            name: "temperature", table: "project_agent_versions", type: "numeric(3,2)", precision: 3, scale: 2,
            nullable: false, defaultValue: 0.20m, oldClrType: typeof(decimal), oldType: "numeric(3,2)",
            oldPrecision: 3, oldScale: 2, oldNullable: true);
    }
}

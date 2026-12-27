using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class MoveCatalogAndProjectSchemas : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "project");
        migrationBuilder.EnsureSchema(name: "catalog");

        migrationBuilder.RenameTable(name: "projects", newSchema: "project");
        migrationBuilder.RenameTable(name: "project_members", newSchema: "project");
        migrationBuilder.RenameTable(name: "project_agents", newSchema: "project");
        migrationBuilder.RenameTable(name: "project_agent_versions", newSchema: "project");
        migrationBuilder.RenameTable(name: "project_agent_tools", newSchema: "project");
        migrationBuilder.RenameTable(name: "project_mcp_servers", newSchema: "project");
        migrationBuilder.RenameTable(name: "conversations", newSchema: "project");
        migrationBuilder.RenameTable(name: "conversation_messages", newSchema: "project");
        migrationBuilder.RenameTable(name: "team_members", newSchema: "project");
        migrationBuilder.RenameTable(name: "disciplines", newSchema: "catalog");
        migrationBuilder.RenameTable(name: "agents", newSchema: "catalog");
        migrationBuilder.RenameTable(name: "agent_versions", newSchema: "catalog");
        migrationBuilder.RenameTable(name: "tools", newSchema: "catalog");
        migrationBuilder.RenameTable(name: "agent_tools", newSchema: "catalog");
        migrationBuilder.RenameTable(name: "tool_permissions", newSchema: "catalog");
        migrationBuilder.RenameTable(name: "mcp_servers", newSchema: "catalog");
        migrationBuilder.RenameTable(name: "mcp_tools", newSchema: "catalog");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameTable(name: "projects", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "project_members", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "project_agents", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "project_agent_versions", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "project_agent_tools", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "project_mcp_servers", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "conversations", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "conversation_messages", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "team_members", schema: "project", newSchema: "public");
        migrationBuilder.RenameTable(name: "disciplines", schema: "catalog", newSchema: "public");
        migrationBuilder.RenameTable(name: "agents", schema: "catalog", newSchema: "public");
        migrationBuilder.RenameTable(name: "agent_versions", schema: "catalog", newSchema: "public");
        migrationBuilder.RenameTable(name: "tools", schema: "catalog", newSchema: "public");
        migrationBuilder.RenameTable(name: "agent_tools", schema: "catalog", newSchema: "public");
        migrationBuilder.RenameTable(name: "tool_permissions", schema: "catalog", newSchema: "public");
        migrationBuilder.RenameTable(name: "mcp_servers", schema: "catalog", newSchema: "public");
        migrationBuilder.RenameTable(name: "mcp_tools", schema: "catalog", newSchema: "public");
    }
}

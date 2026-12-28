using System.Globalization;
using YuMes.Agentic.Mcp;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Mcp.Helpers;

internal static class McpToolImport
{
    public static bool IsValidSelection(string[] selected) =>
        selected is { Length: > 0 and <= 100 } &&
        selected.Distinct(StringComparer.Ordinal).Count() == selected.Length;

    public static bool IsValidName(string name) =>
        !string.IsNullOrWhiteSpace(name) &&
        name.Length <= Tool.NameLimit &&
        name.All(character => char.IsAsciiLetterOrDigit(character) || character is '_' or '-');

    public static Task<bool> SaveAsync(
        McpServer server,
        McpServerConnectionSettings connection,
        string[] selected,
        IReadOnlyList<McpToolMetadata> discovered,
        IMcpServerRepository servers,
        IMcpToolRepository remoteTools,
        IToolRepository tools,
        IUnitOfWork unitOfWork,
        CancellationToken token) =>
        unitOfWork.ExecuteAsync(async ct =>
        {
            // Discovery must still refer to the active connection at the time of import.
            if (await servers.GetConnectionSettingsAsync(server.Id, ct) != connection)
            {
                return false;
            }

            var existing = await remoteTools.ListByServerIdAsync(server.Id, ct);
            var entries = new List<(Tool Tool, McpTool Remote, McpTool? Previous)>();

            foreach (var name in selected)
            {
                var descriptor = discovered.SingleOrDefault(candidate => candidate.Name == name);
                if (descriptor is null || !IsValidName(name))
                {
                    return false;
                }

                var previous = existing.SingleOrDefault(candidate => candidate.RemoteName == name);
                if (previous is not null && await tools.GetByIdAsync(previous.ToolId, ct) is not null)
                {
                    return false;
                }

                var (tool, remote) = CreateEntry(server, descriptor);
                entries.Add((tool, remote, previous));
            }

            foreach (var (tool, remote, previous) in entries)
            {
                if (previous is not null)
                {
                    remoteTools.Remove(previous);
                }

                tools.Add(tool);
                remoteTools.Add(remote);
            }

            return true;
        }, true, _ => false, token);

    public static (Tool Tool, McpTool Remote) CreateEntry(McpServer server, McpToolMetadata descriptor)
    {
        var name = descriptor.Name;
        var displayName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.Replace('_', ' '));
        var description = string.IsNullOrWhiteSpace(descriptor.Description) ? name : descriptor.Description;
        var tool = Tool.Create(name, displayName, description, ToolType.Mcp, descriptor.InputSchema);

        return (tool, McpTool.Create(tool, server, name));
    }
}

using YuMes.Agentic.Consts;

namespace YuMes.Agentic.Context;

/// <summary>Validates the shape and size of host-supplied context.</summary>
internal static class ContextValidator
{
    internal static void Validate(AgentContext? context, ContextOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();

        if (context is null)
        {
            return;
        }

        ArgumentNullException.ThrowIfNull(context.Items);

        if (context.Items.Count > options.MaxItems)
        {
            throw new ArgumentException(ContextValidatorMessages.ContextContainsTooManyItems, nameof(context));
        }

        long totalLength = 0;

        foreach (var item in context.Items)
        {
            if (item is null ||
                string.IsNullOrWhiteSpace(item.Name) ||
                string.IsNullOrWhiteSpace(item.Content))
            {
                throw new ArgumentException(ContextValidatorMessages.ContextItemsRequireNameContent, nameof(context));
            }

            if (item.Name.Length > options.MaxNameLength || item.Content.Length > options.MaxContentLength)
            {
                throw new ArgumentException(ContextValidatorMessages.ContextItemExceedsAllowedLength, nameof(context));
            }

            totalLength += (long)item.Name.Length + item.Content.Length;

            if (totalLength > options.MaxTotalLength)
            {
                throw new ArgumentException(ContextValidatorMessages.ContextExceedsTotalAllowedLength, nameof(context));
            }
        }
    }
}

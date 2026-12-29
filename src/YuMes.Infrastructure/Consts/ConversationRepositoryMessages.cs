namespace YuMes.Infrastructure.Consts;

internal static class ConversationRepositoryMessages
{
    public const string ActiveTransactionRequired = "Appending a turn requires an active database transaction.";
    public const string PositiveCursorRequired = "A cursor must be a positive sequence.";
}

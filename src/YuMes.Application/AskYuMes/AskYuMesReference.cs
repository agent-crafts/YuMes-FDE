namespace YuMes.Application.AskYuMes;

internal static class AskYuMesReference
{
    private static readonly Lazy<string> Reference = new(ReadReference);

    public static string Text => Reference.Value;

    private static string ReadReference()
    {
        using var stream = typeof(AskYuMesReference).Assembly
            .GetManifestResourceStream("YuMes.Application.AskYuMes.Reference.md")
            ?? throw new InvalidOperationException("The YuMes product reference is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

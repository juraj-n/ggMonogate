namespace MonogateApp.Shared.Validation;

public static class ImageRules
{
    public const int MaxSizeBytes = 2 * 1024 * 1024;

    public static IReadOnlyList<string> ContentTypes { get; } = ["image/png", "image/jpeg"];
}
namespace PinWindow;

internal static class AppLocalization
{
    private static string _language = "ru";

    public static string Language => _language;

    public static string NormalizeLanguage(string? language)
    {
        if (string.Equals(language, "en", StringComparison.OrdinalIgnoreCase))
            return "en";
        if (
            string.Equals(language, "zh", StringComparison.OrdinalIgnoreCase)
            || string.Equals(language, "zh-CN", StringComparison.OrdinalIgnoreCase)
        )
            return "zh";

        return "ru";
    }

    public static void SetLanguage(string? language) => _language = NormalizeLanguage(language);

    public static string Text(string russian, string english, string simplifiedChinese) =>
        _language switch
        {
            "en" => english,
            "zh" => simplifiedChinese,
            _ => russian,
        };
}

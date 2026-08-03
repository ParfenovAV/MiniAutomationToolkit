namespace MiniAutomationToolkit.Core.Extensions;

// Методы расширения для строк
public static class StringExtensions
{
    // Поддерживаемые схемы веб-адреса
    private const string HttpScheme = "http://";
    private const string HttpsScheme = "https://";

    // true, если строка начинается со схемы http:// или https://
    public static bool HasHttpScheme(this string? input)
    {
        // null, пустая строка и строка из пробелов схемой не являются
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        // OrdinalIgnoreCase: регистр схемы не учитывается
        return input.StartsWith(HttpScheme, StringComparison.OrdinalIgnoreCase)
            || input.StartsWith(HttpsScheme, StringComparison.OrdinalIgnoreCase);
    }
}

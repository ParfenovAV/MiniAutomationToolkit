namespace MiniAutomationToolkit.Core.Validation;

// Собственное исключение для ошибок проверки аргументов
public class ValidationException : Exception
{
    // Текст сообщения передаётся в базовый класс Exception
    public ValidationException(string message)
        : base(message)
    {
    }
}

namespace MiniAutomationToolkit.Core.Validation;

// Повторяющиеся проверки аргументов публичных методов
public static class Guard
{
    // Пропускает положительные числа, для нуля и отрицательных бросает исключение
    public static void EnsurePositive(
        int number,
        string parameterName = "number")
    {
        // Ноль положительным не считается, поэтому сравнение нестрогое
        if (number <= 0)
        {
            throw new ValidationException(
                $"Validation failed: {parameterName} must be positive. Value: {number}");
        }
    }
}

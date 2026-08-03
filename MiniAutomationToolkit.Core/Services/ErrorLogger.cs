namespace MiniAutomationToolkit.Core.Services;

// Чтение файла с записью ожидаемых ошибок в текстовый лог
public class ErrorLogger
{
    // Возвращает содержимое файла или null, если чтение не удалось
    public string? TryReadFile(
        string sourceFilePath,
        string logFilePath)
    {
        try
        {
            return File.ReadAllText(sourceFilePath);
        }
        // Перехватываем только ожидаемые ошибки доступа к файлу,
        // все прочие исключения уходят наверх
        catch (Exception ex) when (ex is FileNotFoundException or UnauthorizedAccessException)
        {
            AppendToLog(ex, logFilePath);
            return null;
        }
    }

    // Дописывает одну строку в лог, не затирая предыдущие записи
    private static void AppendToLog(Exception exception, string logFilePath)
    {
        // Формат записи задан заданием: дата и время | тип | сообщение
        string record =
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {exception.GetType().Name} | {exception.Message}";

        // AppendAllText создаёт файл при первом вызове и дополняет при следующих.
        // Перевод строки нужен, чтобы каждая запись была отдельной строкой
        File.AppendAllText(logFilePath, record + Environment.NewLine);
    }
}
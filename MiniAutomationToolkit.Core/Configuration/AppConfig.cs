using System.Globalization;

namespace MiniAutomationToolkit.Core.Configuration;

// Параметры запуска, прочитанные из текстового файла формата key=value
public class AppConfig
{
    // Значения хранятся строками, приватно — снаружи словарь не изменить
    private readonly Dictionary<string, string> _settings = new();

    public AppConfig(string configFilePath)
    {
        // Файл читается целиком, построчно
        string[] lines = File.ReadAllLines(configFilePath);

        foreach (string line in lines)
        {
            // Пустые строки и строки из пробелов параметрами не являются
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            // Строка-комментарий: TrimStart убирает отступ слева перед проверкой
            if (line.TrimStart().StartsWith("#"))
            {
                continue;
            }

            // Ограничение в 2 части: делим только по первому '=',
            // чтобы знаки '=' внутри значения остались на месте
            string[] parts = line.Split('=', 2);

            // Нет '=' — строка не является парой ключ-значение
            if (parts.Length != 2)
            {
                throw new InvalidDataException($"Invalid configuration line: {line}");
            }

            string key = parts[0].Trim();
            string value = parts[1].Trim();

            // Пустой ключ сделал бы параметр недоступным
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidDataException($"Invalid configuration line: {line}");
            }

            // Повторяющийся ключ — ошибка конфигурации:
            // непонятно, какое из двух значений считать верным
            if (_settings.ContainsKey(key))
            {
                throw new InvalidDataException($"Duplicate configuration key: {key}");
            }

            _settings[key] = value;
        }
    }

    // Возвращает значение параметра, приведённое к запрошенному типу
    public T GetSetting<T>(string key)
    {
        // TryGetValue не бросает исключение, а сообщает результат поиска
        if (!_settings.TryGetValue(key, out string? value))
        {
            throw new KeyNotFoundException($"Configuration key not found: {key}");
        }

        try
        {
            // InvariantCulture: разделитель дробной части всегда точка,
            // иначе на русской локали "1.5" не преобразуется
            return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
        {
            // Сообщение содержит ключ и ожидаемый тип, как требует задание
            throw new InvalidDataException(
                $"Cannot convert setting '{key}' to type {typeof(T).Name}. Value: {value}");
        }
    }
}

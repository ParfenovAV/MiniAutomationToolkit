namespace MiniAutomationToolkit.Core.Helpers;

// Поиск файлов нужного типа в списке имён
public static class FileSearcher
{
    // Расширение файла скриншота
    private const string ScreenshotExtension = ".png";

    // Возвращает имя первого скриншота в списке
    public static string FindFirstScreenshot(List<string> fileNames)
    {
        // Where оставляет только имена с расширением .png,
        // OrdinalIgnoreCase делает сравнение независимым от регистра.
        // ToList сразу выполняет фильтрацию, чтобы не проходить список дважды
        List<string> screenshots = fileNames
            .Where(name => name.EndsWith(ScreenshotExtension, StringComparison.OrdinalIgnoreCase))
            .ToList();

        // Any проверяет, нашлось ли хоть одно совпадение
        if (!screenshots.Any())
        {
            throw new FileNotFoundException("No screenshots found in the provided list.");
        }

        // FirstOrDefault берёт первый найденный элемент.
        // Any выше уже гарантировал, что список не пуст,
        // поэтому null здесь невозможен — отсюда оператор !
        return screenshots.FirstOrDefault()!;
    }
}

using MiniAutomationToolkit.Core.Helpers;
using MiniAutomationToolkit.Core.Models;
using MiniAutomationToolkit.Core.Services;

Console.WriteLine("MiniAutomationToolkit started");
Console.WriteLine();

Console.WriteLine("=== Task 2. Discount calculator ===");

// Подготовка входных данных: наборы "сумма заказа + тип клиента".
// Включены суммы ниже 1000, выше 1000 и граничное значение 1000.
var orders = new (decimal Amount, ClientType Client)[]
{
    (500m, ClientType.Vip),
    (2000m, ClientType.Vip),
    (800m, ClientType.Premium),
    (1000m, ClientType.Premium),   // граничное значение
    (1500m, ClientType.Premium),
    (500m, ClientType.Regular),
    (1500m, ClientType.Regular),
    (1000m, ClientType.Regular)    // граничное значение
};

// Вызов метода библиотеки и вывод результата в заданном формате.
foreach (var (amount, client) in orders)
{
    decimal discount = DiscountCalculator.CalculateDiscount(amount, client);
    Console.WriteLine($"Client: {client}, amount: {amount:0.##}, discount: {discount:0.##}");
}



Console.WriteLine();
Console.WriteLine("=== Task 3. File searcher ===");

// 20 перемешанных имён: скриншоты, логи и текстовые файлы.
// Расширения намеренно в разном регистре
var fileNames = new List<string>
{
    "error_2024.log",
    "debug.txt",
    "app_startup.log",
    "notes.txt",
    "SCREEN_015.PNG",     // первый скриншот, расширение заглавными
    "screen_001.png",
    "trace.log",
    "readme.txt",
    "screen_002.png",
    "warnings.log",
    "report.txt",
    "screen_003.Png",
    "selenium.log",
    "data.txt",
    "screen_004.png",
    "errors_old.log",
    "todo.txt",
    "screen_006.png",
    "console.log",
    "summary.txt"
};

// Успешный сценарий: скриншоты в списке есть
string firstScreenshot = FileSearcher.FindFirstScreenshot(fileNames);
Console.WriteLine($"First screenshot: {firstScreenshot}");

// Список без единого .png для проверки ошибочного сценария
var fileNamesWithoutScreenshots = new List<string>
{
    "error_2024.log",
    "debug.txt",
    "app_startup.log",
    "notes.txt",
    "trace.log",
    "readme.txt"
};

// try/catch не даёт приложению завершиться из-за ожидаемой ошибки
try
{
    FileSearcher.FindFirstScreenshot(fileNamesWithoutScreenshots);
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Expected error: {ex.Message}");
}
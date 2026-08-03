using MiniAutomationToolkit.Core.Configuration;
using MiniAutomationToolkit.Core.Extensions;
using MiniAutomationToolkit.Core.Helpers;
using MiniAutomationToolkit.Core.Models;
using MiniAutomationToolkit.Core.Pages;
using MiniAutomationToolkit.Core.Repositories;
using MiniAutomationToolkit.Core.Services;
using MiniAutomationToolkit.Core.Simulations;
using MiniAutomationToolkit.Core.Validation;
using System.Diagnostics;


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

Console.WriteLine();
Console.WriteLine("=== Task 4. Immutable user ===");

// Успешное создание корректного пользователя
var user = new UserDto("Alex Smith", "alex@example.com");
Console.WriteLine($"Created user: {user}");

// Равенство по значению: разные объекты с одинаковыми данными равны
var sameUser = new UserDto("Alex Smith", "alex@example.com");
Console.WriteLine($"user == sameUser: {user == sameUser}");
Console.WriteLine($"ReferenceEquals(user, sameUser): {ReferenceEquals(user, sameUser)}");

// Свойства только для чтения: строка ниже не компилируется
// user.Name = "Bob";

// Проверка отсутствия сеттера во время выполнения
bool nameIsWritable = typeof(UserDto).GetProperty(nameof(UserDto.Name))!.CanWrite;
Console.WriteLine($"Name property is writable: {nameIsWritable}");

// Четыре некорректных набора данных из задания
var invalidUsers = new (string Name, string Email)[]
{
    ("", "alex@example.com"),              // пустое имя
    ("Alex Smith", ""),                    // пустой email
    ("Alex Smith", "alex.example.com"),    // email без @
    ("Alex Smith", "alex @example.com")    // email с пробелом
};

// try/catch не даёт ошибочным сценариям завершить приложение
foreach (var (name, email) in invalidUsers)
{
    try
    {
        var invalidUser = new UserDto(name, email);
        Console.WriteLine($"Unexpected success: {invalidUser}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Expected error: {ex.Message}");
    }
}

Console.WriteLine();
Console.WriteLine("=== Task 5. Page objects ===");

// Разные типы страниц лежат в одном списке базового типа
var pages = new List<BasePage>
{
    new LoginPage(),
    new HomePage()
};

//  вызов один, а данные подставляет конкретный класс
foreach (BasePage page in pages)
{
    page.Load();
}

// GroupBy группирует страницы по URL, Where оставляет группы
// с более чем одним элементом, Select берёт сам адрес
List<string> duplicateUrls = pages
    .GroupBy(page => page.Url)
    .Where(group => group.Count() > 1)
    .Select(group => group.Key)
    .ToList();

// Одинаковые адреса у разных страниц — ошибка конфигурации
if (duplicateUrls.Any())
{
    throw new InvalidOperationException(
        $"Duplicate page URLs found: {string.Join(", ", duplicateUrls)}");
}

Console.WriteLine("All page URLs are unique");



Console.WriteLine();
Console.WriteLine("=== Task 6. Application configuration ===");

// AppContext.BaseDirectory — папка с exe, поэтому путь не зависит
// от того, откуда запущено приложение: из Visual Studio или через dotnet run
string configPath = Path.Combine(AppContext.BaseDirectory, "data", "appsettings.txt");
var config = new AppConfig(configPath);

// Один и тот же метод возвращает разные типы — за это отвечает <T>
string baseUrl = config.GetSetting<string>("baseUrl");
int timeout = config.GetSetting<int>("timeout");
bool headless = config.GetSetting<bool>("headless");
int retryCount = config.GetSetting<int>("retryCount");

Console.WriteLine($"baseUrl: {baseUrl} ({baseUrl.GetType().Name})");
Console.WriteLine($"timeout: {timeout} ({timeout.GetType().Name})");
Console.WriteLine($"headless: {headless} ({headless.GetType().Name})");
Console.WriteLine($"retryCount: {retryCount} ({retryCount.GetType().Name})");

// Обработка отсутствующего ключа
try
{
    config.GetSetting<string>("missingKey");
}
catch (KeyNotFoundException ex)
{
    Console.WriteLine($"Expected error: {ex.Message}");
}



Console.WriteLine();
Console.WriteLine("=== Task 7. String extensions ===");

// Тип string? — потому что в наборе есть null
var urls = new string?[]
{
    "https://google.com",
    "http://example.org",
    "ftp://files.example.com",
    null,
    "HTTPS://SITE.EXAMPLE.COM"
};

foreach (string? url in urls)
{
    // Вызов как у метода экземпляра строки — в этом суть метода расширения.
    // На значении null тоже работает и не бросает исключение
    bool hasScheme = url.HasHttpScheme();

    // ?? подставляет текст для null, чтобы в консоли была видна строка,
    // а не пустое место. ,-26 выравнивает столбец по левому краю
    string displayed = url ?? "<null>";
    Console.WriteLine($"{displayed,-26} → {hasScheme.ToString().ToLowerInvariant()}");
}



Console.WriteLine();
Console.WriteLine("=== Task 8. Long operation ===");

var simulator = new LongOperationSimulator();

// Блокирующий вариант — для сравнения с асинхронным
var syncWatch = Stopwatch.StartNew();
string syncResult = simulator.LongOperation();
syncWatch.Stop();
Console.WriteLine($"LongOperation result: {syncResult}, elapsed: {syncWatch.ElapsedMilliseconds} ms");

// Асинхронный вариант: только await, без .Result и .Wait()
var asyncWatch = Stopwatch.StartNew();
string asyncResult = await simulator.LongOperationAsync();
asyncWatch.Stop();
Console.WriteLine($"LongOperationAsync result: {asyncResult}, elapsed: {asyncWatch.ElapsedMilliseconds} ms");



Console.WriteLine();
Console.WriteLine("=== Task 9. Error logger ===");

var logger = new ErrorLogger();

// Пути строятся от папки с exe, как и в Задании 6
string dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
string inputPath = Path.Combine(dataDirectory, "input.txt");
string missingPath = Path.Combine(dataDirectory, "missing.txt");
string logPath = Path.Combine(dataDirectory, "errors.log");

// Сценарий 1: файл существует, метод возвращает содержимое
string? content = logger.TryReadFile(inputPath, logPath);
Console.WriteLine("input.txt content:");
Console.WriteLine(content);

// Сценарий 2: файла нет — метод возвращает null и пишет в лог
string? missingContent = logger.TryReadFile(missingPath, logPath);
Console.WriteLine($"missing.txt result: {(missingContent is null ? "null" : missingContent)}");

// Содержимое созданного лог-файла
Console.WriteLine("errors.log content:");
Console.WriteLine(File.ReadAllText(logPath));


Console.WriteLine();
Console.WriteLine("=== Task 10. Guard validation ===");

// Положительное, отрицательное и граничное значение
int[] numbers = [5, -5, 0];

foreach (int number in numbers)
{
    try
    {
        Guard.EnsurePositive(number);
        Console.WriteLine($"{number} passed validation");
    }
    catch (ValidationException ex)
    {
        Console.WriteLine($"Expected error: {ex.Message}");
    }
}



Console.WriteLine();
Console.WriteLine("=== Task 11. Product repository ===");

// Путь от папки с exe, как в Заданиях 6 и 9
string productsPath = Path.Combine(AppContext.BaseDirectory, "data", "products.csv");

List<Product> products = ProductRepository.LoadFromCsv(productsPath);
Console.WriteLine($"Loaded products: {products.Count}");

// Два бюджета: при 10 товары найдутся, при 1 — нет
decimal[] budgets = [10m, 1m];

foreach (decimal budget in budgets)
{
    List<string> affordable = ProductRepository.GetAffordableProducts(
        products,
        ProductCategory.Food,
        budget);

    Console.WriteLine($"Food products under {budget:0.##}:");

    // Задание требует отдельного сообщения для пустого результата
    if (affordable.Count == 0)
    {
        Console.WriteLine("No products found");
    }
    else
    {
        Console.WriteLine(string.Join(", ", affordable));
    }
}
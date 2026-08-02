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
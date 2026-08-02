using MiniAutomationToolkit.Core.Models;

namespace MiniAutomationToolkit.Core.Services;

// Расчёт суммы скидки по типу клиента и сумме заказа
public static class DiscountCalculator
{
    // Порог повышенной скидки, вынесен в константу, чтобы не дублировать число
    private const decimal LargeOrderThreshold = 1000m;

    // Возвращает сумму скидки в рублях
    public static decimal CalculateDiscount(
        decimal orderAmount,
        ClientType clientType)
    {
        // Проверка входных данных до расчёта
        if (orderAmount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(orderAmount),
                orderAmount,
                "Order amount cannot be negative.");
        }

        // switch-выражение выбирает процент по типу клиента,
        // для Premium и Regular процент зависит ещё и от суммы
        decimal rate = clientType switch
        {
            ClientType.Vip => 0.15m,
            ClientType.Premium => orderAmount > LargeOrderThreshold ? 0.10m : 0.05m,
            ClientType.Regular => orderAmount > LargeOrderThreshold ? 0.05m : 0m,

            // Обязательная ветка: enum хранится как число, поэтому возможно
            // значение вне списка, например (ClientType)42.
            // Без неё компилятор выдаёт предупреждение 
            _ => throw new ArgumentOutOfRangeException(
                nameof(clientType),
                clientType,
                "Unknown client type.")
        };

        // По заданию возвращаем сумму скидки, а не процент
        return orderAmount * rate;
    }
}
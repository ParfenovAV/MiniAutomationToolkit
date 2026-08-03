using System.Globalization;
using MiniAutomationToolkit.Core.Models;

namespace MiniAutomationToolkit.Core.Repositories;

// Загрузка каталога товаров из CSV и выборка по условиям
public static class ProductRepository
{
    // Разделитель полей в CSV
    private const char FieldSeparator = ';';

    // Ожидаемое количество полей в строке данных
    private const int FieldCount = 3;

    // Читает товары из CSV-файла
    public static List<Product> LoadFromCsv(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        var products = new List<Product>();

        // Цикл по индексу, а не foreach: нужен физический номер строки в файле
        for (int index = 0; index < lines.Length; index++)
        {
            // Заголовок считается первой строкой файла
            int lineNumber = index + 1;

            // Заголовок товаром не является
            if (lineNumber == 1)
            {
                continue;
            }

            string line = lines[index];

            // Пустые строки товаром не являются
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            products.Add(ParseLine(line, lineNumber));
        }

        return products;
    }

    // Превращает строку CSV в товар или сообщает, что с ней не так
    private static Product ParseLine(string line, int lineNumber)
    {
        string[] fields = line.Split(FieldSeparator);

        // Полей должно быть ровно три
        if (fields.Length != FieldCount)
        {
            throw new InvalidDataException(
                $"Invalid CSV line {lineNumber}: expected {FieldCount} fields separated by '{FieldSeparator}'.");
        }

        // Пробелы по краям каждого поля не значимы
        string name = fields[0].Trim();
        string priceText = fields[1].Trim();
        string categoryText = fields[2].Trim();

        // Все три поля должны быть непустыми
        if (string.IsNullOrWhiteSpace(name)
            || string.IsNullOrWhiteSpace(priceText)
            || string.IsNullOrWhiteSpace(categoryText))
        {
            throw new InvalidDataException(
                $"Invalid CSV line {lineNumber}: fields cannot be empty.");
        }

        // TryParse не бросает исключение, а сообщает об успехе результатом.
        // InvariantCulture: разделитель дробной части всегда точка
        if (!decimal.TryParse(priceText, CultureInfo.InvariantCulture, out decimal price))
        {
            throw new InvalidDataException(
                $"Invalid CSV line {lineNumber}: price '{priceText}' is not a valid number.");
        }

        // Отрицательная цена бессмысленна
        if (price < 0)
        {
            throw new InvalidDataException(
                $"Invalid CSV line {lineNumber}: price cannot be negative. Value: {priceText}");
        }

        // ignoreCase: категория в файле может быть в любом регистре
        if (!Enum.TryParse(categoryText, ignoreCase: true, out ProductCategory category))
        {
            throw new InvalidDataException(
                $"Invalid CSV line {lineNumber}: unknown category '{categoryText}'.");
        }

        return new Product(name, price, category);
    }

    // Возвращает названия доступных товаров указанной категории
    public static List<string> GetAffordableProducts(
        IEnumerable<Product> products,
        ProductCategory category,
        decimal maxPrice)
    {
        // Одна LINQ-цепочка: фильтр по категории, фильтр по цене,
        // сортировка по цене и названию, проекция в названия
        return products
            .Where(product => product.Category == category)
            .Where(product => product.Price < maxPrice)
            .OrderBy(product => product.Price)
            .ThenBy(product => product.Name)
            .Select(product => product.Name)
            .ToList();
    }
}

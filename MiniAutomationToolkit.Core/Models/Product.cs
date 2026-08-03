namespace MiniAutomationToolkit.Core.Models;

// Товар каталога: название, цена и категория
public record Product(string Name, decimal Price, ProductCategory Category);

namespace MiniAutomationToolkit.Core.Pages;

// Основа Page Object Model: общая часть всех страниц
public abstract class BasePage
{
    // Адрес страницы, каждый наследник обязан задать свой
    public abstract string Url { get; }

    // Отображаемое имя страницы, каждый наследник обязан задать своё
    public abstract string PageName { get; }

    // Общая логика загрузки, чтобы не дублировать её в наследниках.
    // virtual позволяет наследнику при необходимости переопределить поведение
    public virtual void Load()
    {
        Console.WriteLine($"Loading page: {PageName} at {Url}");
    }
}
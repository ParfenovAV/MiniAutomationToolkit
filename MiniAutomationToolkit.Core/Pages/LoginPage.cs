namespace MiniAutomationToolkit.Core.Pages;

// Страница входа
public class LoginPage : BasePage
{
    // override обязателен: свойства базового класса абстрактные
    public override string Url => "/login";

    public override string PageName => "Login Page";
}

namespace MiniAutomationToolkit.Core.Models;

// Неизменяемая модель пользователя, данные проверяются при создании
public record UserDto
{
    // Только get — значение задаётся в конструкторе и больше не меняется
    public string Name { get; }
    public string Email { get; }

    public UserDto(string name, string email)
    {
        // Имя не должно быть пустым или состоять из пробелов
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }

        // Три требования к email сразу: не пустой, содержит @, без пробелов.
        // Текст сообщения задан заданием дословно
        if (string.IsNullOrWhiteSpace(email)
            || !email.Contains('@')         // || оператор "или"
            || email.Contains(' '))
        {
            throw new ArgumentException($"Invalid email: {email}");
        }

        // Присваивание происходит только после успешных проверок
        Name = name;
        Email = email;
    }
}
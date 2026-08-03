namespace MiniAutomationToolkit.Core.Simulations;

// Имитация длительной операции в двух вариантах: блокирующем и асинхронном
public class LongOperationSimulator
{
    // Длительность имитируемой операции
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(2);

    // Блокирующий вариант: поток простаивает и ничем другим заняться не может
    public string LongOperation()
    {
        Thread.Sleep(Duration);
        return "Done";
    }

    // Асинхронный вариант: на время ожидания поток освобождается
    public async Task<string> LongOperationAsync()
    {
        await Task.Delay(Duration);
        return "Done";
    }
}

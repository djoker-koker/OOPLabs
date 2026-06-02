using Study.LabWork1.Features.Task2.Abstractions;

namespace Study.LabWork1.Features.Task2.Loggers;

/// <summary>
/// Логгер для записи сообщений в консоль.
/// </summary>
public sealed class ConsoleLogger : ILogger
{
    /// <inheritdoc />
    public void Log(string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        Console.WriteLine(message);
    }
}

namespace Study.LabWork1.Features.Task2.Abstractions;

/// <summary>
/// Общий интерфейс логгера.
/// </summary>
public interface ILogger
{
    /// <summary>
    /// Записывает сообщение в лог.
    /// </summary>
    /// <param name="message">Сообщение для записи.</param>
    void Log(string message);
}

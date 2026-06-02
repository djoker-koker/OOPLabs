using Study.LabWork1.Features.Task2.Abstractions;
using Study.LabWork1.Features.Task2.Loggers;

namespace Study.LabWork1.Features.Task2;

/// <summary>
/// Фабрика для создания логгеров разных типов.
/// </summary>
public sealed class LoggerFactory
{
    private const string DefaultLogFilePath = "logs/application.log";
    private const string DefaultServerUrl = "https://log-server.example/api/logs";

    /// <summary>
    /// Создаёт логгер выбранного типа.
    /// </summary>
    /// <param name="loggerType">Тип логгера.</param>
    /// <param name="destination">Путь к файлу или адрес сервера для логгеров, которым нужен получатель.</param>
    /// <returns>Экземпляр логгера.</returns>
    public ILogger CreateLogger(LoggerType loggerType, string destination = null)
    {
        return loggerType switch
        {
            LoggerType.Console => new ConsoleLogger(),
            LoggerType.File => new FileLogger(destination ?? DefaultLogFilePath),
            LoggerType.RemoteServer => new RemoteServerLogger(destination ?? DefaultServerUrl),
            _ => throw new NotSupportedException($"Тип логгера '{loggerType}' не поддерживается.")
        };
    }
}

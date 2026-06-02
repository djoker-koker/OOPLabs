using Study.LabWork1.Features.Task2;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1() => throw new NotImplementedException();

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2()
    {
        var loggerFactory = new LoggerFactory();

        var consoleLogger = loggerFactory.CreateLogger(LoggerType.Console);
        var fileLogger = loggerFactory.CreateLogger(LoggerType.File);
        var remoteServerLogger = loggerFactory.CreateLogger(LoggerType.RemoteServer);

        consoleLogger.Log("Сообщение записано в консоль.");
        fileLogger.Log("Сообщение записано в файл.");
        remoteServerLogger.Log("Сообщение отправлено на удалённый сервер.");
    }

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3() => throw new NotImplementedException();
}

namespace Study.LabWork1.Features.Task2;

/// <summary>
/// Тип доступного логгера.
/// </summary>
public enum LoggerType
{
    /// <summary>
    /// Логгер для записи в консоль.
    /// </summary>
    Console = 1,

    /// <summary>
    /// Логгер для записи в файл.
    /// </summary>
    File = 2,

    /// <summary>
    /// Логгер для отправки на удалённый сервер.
    /// </summary>
    RemoteServer = 3
}

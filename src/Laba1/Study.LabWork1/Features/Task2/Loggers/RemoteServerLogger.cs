using Study.LabWork1.Features.Task2.Abstractions;

namespace Study.LabWork1.Features.Task2.Loggers;

/// <summary>
/// Логгер, имитирующий отправку сообщений на удалённый сервер.
/// </summary>
public sealed class RemoteServerLogger : ILogger
{
    private readonly List<string> _sentMessages = new();

    /// <summary>
    /// Адрес удалённого сервера.
    /// </summary>
    public string ServerUrl { get; }

    /// <summary>
    /// Отправленные сообщения.
    /// </summary>
    public IReadOnlyCollection<string> SentMessages => _sentMessages.AsReadOnly();

    /// <summary>
    /// Создаёт логгер удалённого сервера.
    /// </summary>
    /// <param name="serverUrl">Адрес удалённого сервера.</param>
    public RemoteServerLogger(string serverUrl)
    {
        if (string.IsNullOrWhiteSpace(serverUrl))
        {
            throw new ArgumentException("Адрес удалённого сервера не может быть пустым.", nameof(serverUrl));
        }

        ServerUrl = serverUrl;
    }

    /// <inheritdoc />
    public void Log(string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        _sentMessages.Add($"POST {ServerUrl}: {message}");
    }
}

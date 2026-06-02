using Study.LabWork1.Features.Task2.Abstractions;

namespace Study.LabWork1.Features.Task2.Loggers;

/// <summary>
/// Логгер для записи сообщений в файл.
/// </summary>
public sealed class FileLogger : ILogger
{
    /// <summary>
    /// Путь к файлу логов.
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// Создаёт файловый логгер.
    /// </summary>
    /// <param name="filePath">Путь к файлу логов.</param>
    public FileLogger(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Путь к файлу логов не может быть пустым.", nameof(filePath));
        }

        FilePath = filePath;
    }

    /// <inheritdoc />
    public void Log(string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        string directoryPath = Path.GetDirectoryName(FilePath);

        if (!string.IsNullOrWhiteSpace(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        File.AppendAllText(FilePath, message + Environment.NewLine);
    }
}

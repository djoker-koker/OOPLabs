using Study.LabWork1.Features.Task2;
using Study.LabWork1.Features.Task2.Loggers;

namespace Study.LabWork1.UnitTests.Features.Task2;

[TestFixture]
internal sealed class LoggerFactoryTests
{
    [Test]
    public void CreateLogger_WithConsoleType_ShouldReturnConsoleLogger()
    {
        var factory = new LoggerFactory();

        var logger = factory.CreateLogger(LoggerType.Console);

        Assert.That(logger, Is.TypeOf<ConsoleLogger>());
    }

    [Test]
    public void CreateLogger_WithFileType_ShouldReturnFileLogger()
    {
        var factory = new LoggerFactory();
        string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".log");

        var logger = factory.CreateLogger(LoggerType.File, filePath);

        Assert.That(logger, Is.TypeOf<FileLogger>());
        Assert.That(((FileLogger)logger).FilePath, Is.EqualTo(filePath));
    }

    [Test]
    public void CreateLogger_WithRemoteServerType_ShouldReturnRemoteServerLogger()
    {
        var factory = new LoggerFactory();
        string serverUrl = "https://example.com/logs";

        var logger = factory.CreateLogger(LoggerType.RemoteServer, serverUrl);

        Assert.That(logger, Is.TypeOf<RemoteServerLogger>());
        Assert.That(((RemoteServerLogger)logger).ServerUrl, Is.EqualTo(serverUrl));
    }

    [Test]
    public void ConsoleLogger_Log_ShouldWriteMessageToConsole()
    {
        var logger = new ConsoleLogger();
        using var stringWriter = new StringWriter();
        TextWriter originalOutput = Console.Out;

        try
        {
            Console.SetOut(stringWriter);

            logger.Log("console message");
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        Assert.That(stringWriter.ToString(), Is.EqualTo("console message" + Environment.NewLine));
    }

    [Test]
    public void FileLogger_Log_ShouldAppendMessageToFile()
    {
        string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".log");
        var logger = new FileLogger(filePath);

        logger.Log("first message");
        logger.Log("second message");

        string[] lines = File.ReadAllLines(filePath);

        Assert.That(lines, Is.EqualTo(new[] { "first message", "second message" }));
    }

    [Test]
    public void RemoteServerLogger_Log_ShouldStoreSentMessage()
    {
        var logger = new RemoteServerLogger("https://example.com/logs");

        logger.Log("remote message");

        Assert.That(logger.SentMessages, Is.EqualTo(new[] { "POST https://example.com/logs: remote message" }));
    }

    [Test]
    public void CreateLogger_WithUnknownType_ShouldThrow()
    {
        var factory = new LoggerFactory();

        Assert.Throws<NotSupportedException>(() => factory.CreateLogger((LoggerType)999));
    }
}

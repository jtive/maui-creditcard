using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace MauiAppPersonalInfo.Services;

public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly string _logDirectory;
    private readonly ConcurrentDictionary<string, FileLogger> _loggers = new();

    public FileLoggerProvider(string logDirectory)
    {
        _logDirectory = logDirectory;
        Directory.CreateDirectory(_logDirectory);
    }

    public ILogger CreateLogger(string categoryName)
    {
        return _loggers.GetOrAdd(categoryName, name => new FileLogger(_logDirectory, name));
    }

    public void Dispose()
    {
        foreach (var logger in _loggers.Values)
        {
            logger.Dispose();
        }
        _loggers.Clear();
    }
}

public sealed class FileLogger : ILogger, IDisposable
{
    private readonly string _categoryName;
    private readonly string _filePath;
    private readonly object _lockObj = new();

    public FileLogger(string logDirectory, string categoryName)
    {
        _categoryName = categoryName;
        var fileName = "app.log";
        _filePath = Path.Combine(logDirectory, fileName);
    }

    public IDisposable BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        var timestamp = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz");
        var message = formatter(state, exception);
        var line = $"{timestamp} [{logLevel}] {_categoryName}: {message}";
        if (exception != null)
        {
            line += Environment.NewLine + exception;
        }

        lock (_lockObj)
        {
            File.AppendAllText(_filePath, line + Environment.NewLine);
        }
    }

    public void Dispose() { }

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();
        public void Dispose() { }
    }
}



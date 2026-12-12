using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Helpers;

internal sealed class CapturingLogger<T> : ILogger<T>
{
    private readonly ConcurrentQueue<CapturedLogEntry> _entries = [];
    private readonly ITestOutputHelper _output;

    public CapturingLogger(ITestOutputHelper output)
    {
        this._output = output;
    }

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return true;
    }

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter
    )
    {
        string message = formatter(arg1: state, arg2: exception);
        this._entries.Enqueue(new(Level: logLevel, Message: message));
        this._output.WriteLine(message);
    }

    public IReadOnlyList<string> MessagesAt(LogLevel logLevel)
    {
        return [.. this._entries.Where(entry => entry.Level == logLevel).Select(entry => entry.Message)];
    }
}

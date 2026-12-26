using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Ghips.Autotriaje.Api.Tests.Soporte;

/// <summary>
/// Guarda en memoria todo lo que la aplicación escribiría en sus logs, incluido el contexto (scopes)
/// que el framework agrega a cada línea.
/// </summary>
public sealed class CapturaLogs : ILoggerProvider, ISupportExternalScope
{
    private readonly ConcurrentQueue<string> _lineas = new();
    private IExternalScopeProvider _contexto = new LoggerExternalScopeProvider();

    public string Texto => string.Join('\n', _lineas);

    public ILogger CreateLogger(string categoryName) => new Registrador(this);

    public void SetScopeProvider(IExternalScopeProvider scopeProvider) => _contexto = scopeProvider;

    public void Dispose()
    {
    }

    private sealed class Registrador(CapturaLogs captura) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => captura._contexto.Push(state);

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            var contexto = new List<string>();
            captura._contexto.ForEachScope((valor, lista) => lista.Add($"{valor}"), contexto);

            captura._lineas.Enqueue(
                $"{logLevel}: {formatter(state, exception)} {exception} [{string.Join(" | ", contexto)}]");
        }
    }
}

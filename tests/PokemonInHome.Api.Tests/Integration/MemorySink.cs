using System.Collections.Concurrent;
using Serilog.Core;
using Serilog.Events;

namespace PokemonInHome.Api.Tests.Integration;

internal sealed class MemorySink : ILogEventSink
{
    public ConcurrentQueue<LogEvent> Events { get; } = [];

    public void Emit(LogEvent logEvent) => Events.Enqueue(logEvent);
}

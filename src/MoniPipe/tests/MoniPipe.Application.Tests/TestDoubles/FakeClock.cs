using MoniPipe.Application.Abstractions;

namespace MoniPipe.Application.Tests.TestDoubles;

public sealed class FakeClock : IClock
{
    public DateTimeOffset UtcNow { get; set; } = DateTimeOffset.Parse("2026-04-01T12:00:00Z");

    public void Advance(TimeSpan by) => UtcNow = UtcNow.Add(by);
}

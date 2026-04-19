using MoniPipe.Application.Abstractions;

namespace MoniPipe.Infrastructure.Clock;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

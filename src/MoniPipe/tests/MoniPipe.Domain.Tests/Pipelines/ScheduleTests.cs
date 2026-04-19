using FluentAssertions;
using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Domain.Tests.Pipelines;

public class ScheduleTests
{
    [Theory]
    [InlineData("0 * * * *")]
    [InlineData("*/5 * * * *")]
    [InlineData("0 0 * * *")]
    public void Parse_ValidCron_Succeeds(string expression)
    {
        var result = Schedule.Parse(expression);

        result.IsSuccess.Should().BeTrue();
        result.Value.Expression.Should().Be(expression);
    }

    [Theory]
    [InlineData("not a cron")]
    [InlineData("")]
    [InlineData("99 99 99 99 99")]
    public void Parse_InvalidCron_Fails(string expression)
    {
        var result = Schedule.Parse(expression);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Schedule.ParseFailed);
    }

    [Fact]
    public void NextOccurrence_EveryMinute_IsOneMinuteLater()
    {
        var schedule = Schedule.Parse("* * * * *").Value;
        var after = DateTimeOffset.Parse("2026-04-01T10:30:05Z");

        var next = schedule.NextOccurrence(after);

        next.Should().Be(DateTimeOffset.Parse("2026-04-01T10:31:00Z"));
    }
}

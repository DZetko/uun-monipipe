using FluentAssertions;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Domain.Tests.Alerts;

public class AlertConditionTests
{
    [Theory]
    [InlineData("runtime > 10m")]
    [InlineData("status == failed")]
    [InlineData("runtime > 30s && status == failed")]
    [InlineData("runtime >= 1h && runtime <= 2h && status == success")]
    public void Parse_Valid_Succeeds(string input)
    {
        var result = AlertCondition.Parse(input);
        result.IsSuccess.Should().BeTrue();
    }

    [Theory]
    [InlineData("runtime")]
    [InlineData("status ==")]
    [InlineData("runtime > 10")]
    [InlineData("foo > 5m")]
    [InlineData("runtime > 10m && ")]
    public void Parse_Invalid_Fails(string input)
    {
        var result = AlertCondition.Parse(input);
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.AlertCondition.ParseFailed);
    }

    [Fact]
    public void Evaluate_StatusFailed_Matches()
    {
        var condition = AlertCondition.Parse("status == failed").Value;
        var run = CompletedRun(RunStatus.Failed, TimeSpan.FromSeconds(5));

        condition.Evaluate(run).Should().BeTrue();
    }

    [Fact]
    public void Evaluate_RuntimeGreaterThan_Matches()
    {
        var condition = AlertCondition.Parse("runtime > 10s").Value;
        var run = CompletedRun(RunStatus.Success, TimeSpan.FromSeconds(20));

        condition.Evaluate(run).Should().BeTrue();
    }

    [Fact]
    public void Evaluate_And_RequiresBoth()
    {
        var condition = AlertCondition.Parse("runtime > 10s && status == failed").Value;

        condition.Evaluate(CompletedRun(RunStatus.Failed, TimeSpan.FromSeconds(5))).Should().BeFalse();
        condition.Evaluate(CompletedRun(RunStatus.Success, TimeSpan.FromSeconds(20))).Should().BeFalse();
        condition.Evaluate(CompletedRun(RunStatus.Failed, TimeSpan.FromSeconds(20))).Should().BeTrue();
    }

    private static JobRun CompletedRun(RunStatus status, TimeSpan duration)
    {
        var start = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
        var run = JobRun.Create(Guid.NewGuid(), PipelineVersionNumber.First, start).Value;
        run.TransitionTo(RunStatus.Running, start);
        var end = start + duration;
        if (status == RunStatus.Success) run.CompleteWithOutcome(100, end);
        else if (status == RunStatus.Failed) run.FailWith("x", end);
        return run;
    }
}

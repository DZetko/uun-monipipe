using FluentAssertions;
using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Tests.Common;

public class DurationTests
{
    [Theory]
    [InlineData("30s", 30)]
    [InlineData("10m", 600)]
    [InlineData("1h", 3600)]
    public void Parse_ValidInput_ReturnsDuration(string input, int expectedSeconds)
    {
        var result = Duration.Parse(input);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.TotalSeconds.Should().Be(expectedSeconds);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("10")]
    [InlineData("abc")]
    [InlineData("-5m")]
    [InlineData("10d")]
    public void Parse_InvalidInput_ReturnsFailure(string input)
    {
        var result = Duration.Parse(input);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Duration.ParseFailed);
    }
}

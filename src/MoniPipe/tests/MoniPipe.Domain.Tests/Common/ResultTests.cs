using FluentAssertions;
using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Tests.Common;

public class ResultTests
{
    private static readonly Error SampleError = new("sample.error", "oops", ErrorType.Validation);

    [Fact]
    public void Success_ExposesValue()
    {
        var result = Result.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void Failure_ExposesError()
    {
        var result = Result.Failure<int>(SampleError);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(SampleError);
    }

    [Fact]
    public void AccessingValueOfFailure_Throws()
    {
        var result = Result.Failure<int>(SampleError);

        var act = () => _ = result.Value;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ImplicitConversion_FromValue_ProducesSuccess()
    {
        Result<string> result = "hello";

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello");
    }

    [Fact]
    public void ImplicitConversion_FromError_ProducesFailure()
    {
        Result<string> result = SampleError;

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(SampleError);
    }
}

using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Abstractions.Decorators;
using MoniPipe.Domain.Common;
using NSubstitute;

namespace MoniPipe.Application.Tests.Decorators;

public sealed record SampleCommand(string Value) : ICommand<string>;

public class ValidatingCommandHandlerTests
{
    [Fact]
    public async Task DelegatesToInner_WhenValid()
    {
        var inner = Substitute.For<ICommandHandler<SampleCommand, string>>();
        inner.HandleAsync(Arg.Any<SampleCommand>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result.Success("ok")));

        var decorator = new ValidatingCommandHandler<SampleCommand, string>(inner, validator: null);

        var result = await decorator.HandleAsync(new SampleCommand("x"), default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("ok");
    }

    [Fact]
    public async Task ShortCircuits_WhenValidationFails()
    {
        var inner = Substitute.For<ICommandHandler<SampleCommand, string>>();
        var validator = Substitute.For<IValidator<SampleCommand>>();
        var failures = new[] { new ValidationFailure("Value", "is required") { ErrorCode = "sample.required" } };
        validator.ValidateAsync(Arg.Any<SampleCommand>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));

        var decorator = new ValidatingCommandHandler<SampleCommand, string>(inner, validator);

        var result = await decorator.HandleAsync(new SampleCommand(""), default);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("sample.required");
        result.Error.Type.Should().Be(ErrorType.Validation);
        await inner.DidNotReceive().HandleAsync(Arg.Any<SampleCommand>(), Arg.Any<CancellationToken>());
    }
}

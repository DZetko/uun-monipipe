using FluentAssertions;
using MoniPipe.Application.Datasets.Commands;
using MoniPipe.Application.Tests.TestDoubles;
using MoniPipe.Domain;
using MoniPipe.Domain.Datasets;
using NSubstitute;

namespace MoniPipe.Application.Tests.Datasets;

public class CreateDatasetCommandHandlerTests
{
    private readonly IDatasetRepository _repository = Substitute.For<IDatasetRepository>();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Succeeds_WhenNameIsFree()
    {
        _repository.GetByNameAsync("orders", Arg.Any<CancellationToken>()).Returns((Dataset?)null);
        var handler = new CreateDatasetCommandHandler(_repository, _clock);

        var result = await handler.HandleAsync(new CreateDatasetCommand("orders", "desc"), default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("orders");
        await _repository.Received(1).SaveAsync(Arg.Any<Dataset>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Fails_WhenNameIsTaken()
    {
        var existing = Dataset.Create("orders", null, _clock.UtcNow).Value;
        _repository.GetByNameAsync("orders", Arg.Any<CancellationToken>()).Returns(existing);
        var handler = new CreateDatasetCommandHandler(_repository, _clock);

        var result = await handler.HandleAsync(new CreateDatasetCommand("orders", null), default);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Dataset.NameTaken);
        await _repository.DidNotReceive().SaveAsync(Arg.Any<Dataset>(), Arg.Any<CancellationToken>());
    }
}

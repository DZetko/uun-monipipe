using FluentAssertions;
using MoniPipe.Domain.Datasets;

namespace MoniPipe.Domain.Tests.Datasets;

public class DatasetTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");

    [Fact]
    public void Create_ValidName_StartsAtSchemaVersionOne()
    {
        var result = Dataset.Create("customer_orders", "Orders stream", Now);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("customer_orders");
        result.Value.SchemaVersion.Should().Be(1);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankName_Fails(string name)
    {
        var result = Dataset.Create(name, null, Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Dataset.NameInvalid);
    }

    [Fact]
    public void BumpSchemaVersion_Increments()
    {
        var dataset = Dataset.Create("x", null, Now).Value;

        dataset.BumpSchemaVersion();
        dataset.BumpSchemaVersion();

        dataset.SchemaVersion.Should().Be(3);
    }
}

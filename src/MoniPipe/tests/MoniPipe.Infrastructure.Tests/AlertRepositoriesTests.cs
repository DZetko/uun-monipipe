using FluentAssertions;
using MoniPipe.Domain.Alerts;
using MoniPipe.Infrastructure.Persistence.Alerts;
using MoniPipe.Infrastructure.Tests.TestDoubles;

namespace MoniPipe.Infrastructure.Tests;

public class AlertRepositoriesTests : IClassFixture<MongoFixture>
{
    private readonly MongoFixture _fixture;

    public AlertRepositoriesTests(MongoFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task AlertRule_Persists_AndListsEnabledPerPipeline()
    {
        var context = _fixture.CreateContext();
        var repo = new AlertRuleRepository(context, new NoopDispatcher());
        var pipelineId = Guid.NewGuid();
        var now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
        var condition = AlertCondition.Parse("status == failed").Value;

        var enabled = AlertRule.Create(pipelineId, "on-fail", condition, AlertSeverity.Warning, now).Value;
        var disabled = AlertRule.Create(pipelineId, "off-fail", condition, AlertSeverity.Warning, now).Value;
        disabled.Update(disabled.Name, disabled.Condition, disabled.Severity, isEnabled: false);

        await repo.SaveAsync(enabled, default);
        await repo.SaveAsync(disabled, default);

        var active = await repo.ListEnabledForPipelineAsync(pipelineId, default);
        active.Should().HaveCount(1);
        active[0].Name.Should().Be("on-fail");
    }

    [Fact]
    public async Task AlertEvent_Persists_AndFiltersBySeverity()
    {
        var context = _fixture.CreateContext();
        var repo = new AlertEventRepository(context, new NoopDispatcher());
        var pipelineId = Guid.NewGuid();
        var now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");

        var warning = AlertEvent.Create(Guid.NewGuid(), Guid.NewGuid(), pipelineId, AlertSeverity.Warning, "warn", now);
        var critical = AlertEvent.Create(Guid.NewGuid(), Guid.NewGuid(), pipelineId, AlertSeverity.Critical, "crit", now);
        await repo.SaveAsync(warning, default);
        await repo.SaveAsync(critical, default);

        var onlyCritical = await repo.ListAsync(pipelineId, AlertSeverity.Critical, 0, 10, default);
        onlyCritical.Should().HaveCount(1);
        onlyCritical[0].Message.Should().Be("crit");
    }
}

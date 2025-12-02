using InstrumentService.Application.Interfaces.Events;

namespace InstrumentService.Application.IntegrationEvents;

public class TestResultsSyncUpCheckedAtMonitoringIntegrationEvent : IntegrationEvent
{
    public List<Guid> TestOrderIds { get; set; } = [];

    public Guid UpdatedBy { get; set; }
}

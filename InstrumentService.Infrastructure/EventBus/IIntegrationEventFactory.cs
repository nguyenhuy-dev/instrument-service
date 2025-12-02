using InstrumentService.Application.Interfaces.Events;

namespace InstrumentService.Infrastructure.EventBus;

public interface IIntegrationEventFactory
{
    IntegrationEvent? CreateEvent(string typeName, string value);
}

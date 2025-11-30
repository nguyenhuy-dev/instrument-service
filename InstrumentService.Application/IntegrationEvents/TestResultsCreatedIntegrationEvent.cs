using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.Interfaces.Events;
namespace InstrumentService.Application.IntegrationEvents
{
    public class TestResultsCreatedIntegrationEvent : IntegrationEvent
    {
        public Guid TestOrderId { get; set; }

        public List<TestResultDto> TestResults { get; set; } = [];

        public Guid CreatedBy { get; set; }
    }
}

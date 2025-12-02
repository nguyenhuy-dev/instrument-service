using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.IntegrationEvents;
using InstrumentService.Application.Interfaces;
using InstrumentService.Application.Interfaces.EventBus;
using InstrumentService.Application.Interfaces.Message;
using Microsoft.Extensions.Logging;
using System.Text.Json;
namespace InstrumentService.Infrastructure.EventHandlers
{
    public class TestResultsSyncUpCheckedAtMonitoringIntegrationEventHandler(
        ILogger<TestResultsSyncUpCheckedAtMonitoringIntegrationEventHandler> logger,
        ITestResultRawRepository testResultRawRepository,
        IEventPublisher eventPublisher)
        : INotificationHandlerMediator<TestResultsSyncUpCheckedAtMonitoringIntegrationEvent>
    {

        private readonly IEventPublisher _eventPublisher = eventPublisher;
        private readonly ILogger<TestResultsSyncUpCheckedAtMonitoringIntegrationEventHandler> _logger = logger;

        private readonly ITestResultRawRepository _testResultRawRepository = testResultRawRepository;

        public async Task Handle(TestResultsSyncUpCheckedAtMonitoringIntegrationEvent notification, CancellationToken cancellationToken)
        {
            var testOrderIds = notification.TestOrderIds;
            var eventId = notification.EventId;

            _logger.LogInformation("Handling list test orders need sync up event: 'EventId' {EventId}", eventId);

            foreach (var testOrderId in testOrderIds)
            {
                var testResultRaws = await _testResultRawRepository.GetTestResultRawsByTestOrderIdAsync(testOrderId, cancellationToken);

                var testResultList = testResultRaws.Select(t => JsonSerializer.Deserialize<TestResultDto>(t.Message));

                var testResultsEvent = new TestResultsSyncUpUpdatedFromInstrumentIntegrationEvent
                {
                    TestOrderId = testOrderId,
                    TestResults = testResultList.ToList()!,
                    UpdatedBy = notification.UpdatedBy
                };

                await _eventPublisher.PublishAsync(testResultsEvent);
            }

            _logger.LogInformation("Handled list test orders need sync up event: 'EventId' {EventId}", eventId);
        }
    }
}

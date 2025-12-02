using Confluent.Kafka;
using InstrumentService.Application.Interfaces.EventBus;
using InstrumentService.Application.Interfaces.Events;
using Microsoft.Extensions.Logging;
using System.Text.Json;
namespace InstrumentService.Infrastructure.EventBus.Kafka
{
    public class KafkaEventPublisher(string topic, IProducer<string, MessageEnvelop> producer, ILogger logger) : IEventPublisher
    {

        private readonly ILogger _logger = logger;

        private readonly IProducer<string, MessageEnvelop> _producer = producer;

        private readonly string _topic = topic;

        public async Task<bool> PublishAsync<TEvent>(TEvent @event) where TEvent : IntegrationEvent
        {
            var json = JsonSerializer.Serialize(@event, @event.GetType());
            _logger.LogInformation("Publishing event {Type} to topic {Topic}: {Event}.", @event.GetType().Name, _topic, json);

            try
            {
                await _producer.ProduceAsync(_topic, new Message<string, MessageEnvelop> { Key = @event.GetType().FullName!, Value = new MessageEnvelop(typeof(TEvent), json) }
                );

                _logger.LogInformation("Published event {@Event}.", @event.EventId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing event {@Event}.", @event.EventId);

                return false;
            }
        }
    }
}

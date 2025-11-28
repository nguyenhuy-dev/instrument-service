using Confluent.Kafka;
using InstrumentService.Application.Interfaces.EventBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;
namespace InstrumentService.Infrastructure.EventBus.Kafka
{
    public static class KafkaEventBusExtensions
    {
        public static IHostApplicationBuilder AddKafkaProducer(this IHostApplicationBuilder builder, string connectionName = "kafka")
        {
            builder.AddKafkaProducer<string, MessageEnvelop>(connectionName,
                settings => { },
                builder =>
                {
                    builder.SetValueSerializer(new MessageEnvelopSerializer());
                }
            );

            return builder;
        }

        public static void AddKafkaEventPublisher(this IHostApplicationBuilder builder, string? topic)
        {
            if (string.IsNullOrWhiteSpace(topic))
                throw new ArgumentNullException(nameof(topic));

            builder.Services.AddTransient<IEventPublisher>(services => new KafkaEventPublisher(topic,
                services.GetRequiredService<IProducer<string, MessageEnvelop>>(),
                services.GetRequiredService<ILoggerFactory>().CreateLogger($"EventPublisher<{topic}>"))
            );
        }
    }

    internal class MessageEnvelopSerializer : ISerializer<MessageEnvelop>
    {
        public byte[] Serialize(MessageEnvelop data, SerializationContext context)
        {
            return JsonSerializer.SerializeToUtf8Bytes(data);
        }
    }
}

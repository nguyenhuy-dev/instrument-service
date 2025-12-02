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

        public static IHostApplicationBuilder AddKafkaMessageEnvelopConsumer(this IHostApplicationBuilder builder, string groupId, string connectionName = "kafka")
        {
            builder.AddKafkaConsumer<string, MessageEnvelop>(connectionName,
                settings =>
                {
                    settings.Config.GroupId = groupId;
                    settings.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
                },
                builder =>
                {
                    builder.SetValueDeserializer(new MessageEnvelopDeserializer());
                }
            );

            return builder;
        }

        public static IHostApplicationBuilder AddKafkaEventConsumer(this IHostApplicationBuilder builder, Action<EventHandlingWorkerOptions>? configureOptions = null, string connectionName = "kafka")
        {
            var options = new EventHandlingWorkerOptions();
            configureOptions?.Invoke(options);

            builder.AddKafkaMessageEnvelopConsumer(options.KafkaGroupId, connectionName);
            builder.Services.AddSingleton(options);
            builder.Services.AddSingleton(services => options.IntegrationEventFactory);
            builder.Services.AddHostedService<EventHandlingService>();

            return builder;
        }
    }

    internal class MessageEnvelopDeserializer : IDeserializer<MessageEnvelop>
    {
        public MessageEnvelop Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            return JsonSerializer.Deserialize<MessageEnvelop>(data) ?? throw new InvalidDataException("Error deserialize data.");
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

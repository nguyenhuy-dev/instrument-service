using InstrumentService.Application.Interfaces.Events;
using System.Text.Json;

namespace InstrumentService.Infrastructure.EventBus;

public class IntegrationEventFactory : IIntegrationEventFactory
{
    public static readonly IntegrationEventFactory Instance = new();

    public IntegrationEvent? CreateEvent(string typeName, string value)
    {
        var t = GetEventType(typeName) ?? throw new InvalidDataException($"Type {typeName} not found.");

        return JsonSerializer.Deserialize(value, t) as IntegrationEvent;
    }

    private static Type? GetEventType(string typeName)
    {
        var t = Type.GetType(typeName);

        var lastDotType = typeName.LastIndexOf('.');
        var typeOnlyName = typeName[(lastDotType + 1)..];

        return t ?? AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t =>
            {
                var lastDotT = t.FullName!.LastIndexOf('.');
                var tName = t.FullName[(lastDotT + 1)..];

                return tName == typeOnlyName;
            });
    }
}

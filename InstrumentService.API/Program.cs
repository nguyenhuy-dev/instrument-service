using InstrumentService.Application.Interfaces.EventBus;
using InstrumentService.Infrastructure.Data;
using InstrumentService.Infrastructure.EventBus;
using InstrumentService.Infrastructure.EventBus.Kafka;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var configuration = builder.Configuration;

configuration.AddJsonFile("/run/secrets/secrets_file", true);

builder.Services.AddDbContext<InstrumentServiceDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

builder.AddKafkaProducer("kafka");
var kafkaTopic = builder.Configuration["EVENT_PUBLISHING_TOPICS"];
if (!string.IsNullOrEmpty(kafkaTopic))
    builder.AddKafkaEventPublisher(kafkaTopic);
else
    builder.Services.AddTransient<IEventPublisher, NullEventPublisher>();


var app = builder.Build();

app.MapOpenApi();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

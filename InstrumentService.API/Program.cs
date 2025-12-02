using IAMService.API.gRPC.Protos;
using InstrumentService.API.Middleware;
using InstrumentService.API.Middleware.Authentication;
using InstrumentService.API.Middleware.Authorization;
using InstrumentService.Application.Interfaces;
using InstrumentService.Application.Interfaces.AuthorizationService;
using InstrumentService.Application.Interfaces.EventBus;
using InstrumentService.Application.Interfaces.gRPCs;
using InstrumentService.Infrastructure.AuthorizationService;
using InstrumentService.Infrastructure.Data;
using InstrumentService.Infrastructure.EventBus;
using InstrumentService.Infrastructure.EventBus.Kafka;
using InstrumentService.Infrastructure.gRPC.Clients;
using InstrumentService.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MonitoringService.API.gRPC.Protos.FlaggingRuleProto;
using MonitoringService.API.gRPC.Protos.TestDefinitionProto;
using Patient_TestOrder_Service.API.gRPC.Protos.PatientProto;
using TestOrderService.API.gRPC.Protos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var configuration = builder.Configuration;

configuration.AddJsonFile("/run/secrets/secrets_file", true);

builder.Services.AddDbContext<InstrumentServiceDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITestResultRawRepository, TestResultRawRepository>();

var applicationAssembly = typeof(InstrumentService.Application.IAssemblyReference).Assembly;
var infrastructureAssembly = typeof(InstrumentService.Infrastructure.IAssemblyReference).Assembly;
builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssemblies(applicationAssembly, infrastructureAssembly);
    }
);

builder.AddKafkaProducer("kafka");
var kafkaTopic = builder.Configuration["EVENT_PUBLISHING_TOPICS"];
if (!string.IsNullOrEmpty(kafkaTopic))
    builder.AddKafkaEventPublisher(kafkaTopic);
else
    builder.Services.AddTransient<IEventPublisher, NullEventPublisher>();

var eventConsumingTopics = configuration["EVENT_CONSUMING_TOPICS"];
if (!string.IsNullOrEmpty(eventConsumingTopics))
    builder.AddKafkaEventConsumer(options =>
        {
            options.ServiceName = "InstrumentService";
            options.KafkaGroupId = "instrument";
            options.Topics.AddRange(eventConsumingTopics.Split(','));
            options.IntegrationEventFactory = IntegrationEventFactory.Instance;
        }
    );
else
    throw new InvalidDataException("'EVENT_CONSUMING_TOPICS' cannot be null.");

builder.Services.AddGrpcClient<TestDefinition.TestDefinitionClient>(o =>
    {
        o.Address = new Uri(configuration["MONITORING_GRPC_URL"] ?? throw new InvalidDataException("Can not read 'MONITORING_GRPC_URL' from env."));
    }
);
builder.Services.AddScoped<ITestDefinitionGrpcClient, TestDefinitionGrpcClient>();

builder.Services.AddGrpcClient<FlaggingRule.FlaggingRuleClient>(o =>
    {
        o.Address = new Uri(configuration["MONITORING_GRPC_URL"] ?? throw new InvalidDataException("Can not read 'MONITORING_GRPC_URL' from env."));
    }
);
builder.Services.AddScoped<IFlaggingRuleGrpcClient, FlaggingRuleGrpcClient>();

builder.Services.AddGrpcClient<TestOrder.TestOrderClient>(o =>
    {
        o.Address = new Uri(configuration["TEST_ORDER_GRPC_URL"] ?? throw new InvalidDataException("Can not read 'TEST_ORDER_GRPC_URL' from env."));
    }
);
builder.Services.AddScoped<ITestOrderGrpcClient, TestOrderGrpcClient>();

builder.Services.AddGrpcClient<PatientService.PatientServiceClient>(o =>
    {
        o.Address = new Uri(configuration["PATIENT_GRPC_URL"] ?? throw new InvalidDataException("Can not read 'PATIENT_GRPC_URL' from env."));
    }
);
builder.Services.AddScoped<IPatientGrpcClient, PatientGrpcClient>();

builder.Services.AddGrpcClient<Privilege.PrivilegeClient>(o =>
    {
        o.Address = new Uri(configuration["IAM_GRPC_URL"] ?? throw new InvalidDataException("Can not read 'IAM_GRPC_URL' from env."));
    }
);
builder.Services.AddScoped<IPrivilegeGrpcClient, PrivilegeGrpcClient>();

builder.Services.AddAuthentication("Token")
    .AddScheme<LabAuthenticationSchemeOptions, LabAuthenticationHandler>("Token", configureOptions =>
        {
            var sectionJwt = configuration.GetSection("Jwt");
            configureOptions.IssuerSigningKey = sectionJwt["SigningKey"] ?? throw new InvalidDataException("'SigningKey' can't be read.");
            configureOptions.ValidIssuer = sectionJwt["Issuer"] ?? throw new InvalidDataException("'Issuer' can't be read.");
            configureOptions.ValidAudience = sectionJwt["Audience"] ?? throw new InvalidDataException("'Audience' can't be read.");
        }
    );
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IAuthorizationCacheService, AuthorizationCacheService>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, DynamicAuthorizationPolicyProvider>();
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        }
    );
});


var app = builder.Build();

app.MapOpenApi();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseMiddleware<AuthenticationGateMiddleware>();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();

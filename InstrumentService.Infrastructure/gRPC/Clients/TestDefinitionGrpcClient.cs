using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.Interfaces.gRPCs;
using Mapster;
using Microsoft.Extensions.Logging;
using MonitoringService.API.gRPC.Protos.TestDefinitionProto;
namespace InstrumentService.Infrastructure.gRPC.Clients
{
    public class TestDefinitionGrpcClient(
        TestDefinition.TestDefinitionClient testDefinitionClient,
        ILogger<TestDefinitionGrpcClient> logger) : ITestDefinitionGrpcClient
    {

        private readonly ILogger<TestDefinitionGrpcClient> _logger = logger;
        private readonly TestDefinition.TestDefinitionClient _testDefinitionClient = testDefinitionClient;

        public async Task<List<TestDefinitionDto>> GetAllTestDefinitions(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Loading GetAllTestDefinitions gRPC...");

            var request = new Empty();

            var response = await _testDefinitionClient.GetAllTestDefinitionsAsync(request, null, null, cancellationToken);

            var testDefinitions = new List<TestDefinitionDto>();
            testDefinitions.AddRange(response.TestDefinitions.Select(t => t.Adapt<TestDefinitionDto>()));

            _logger.LogInformation("Loaded GetAllTestDefinitions gRPC successfully.");

            return testDefinitions;
        }
    }
}

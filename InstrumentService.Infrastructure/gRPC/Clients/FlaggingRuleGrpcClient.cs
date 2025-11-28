using Google.Protobuf.Collections;
using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.Interfaces.gRPCs;
using Mapster;
using Microsoft.Extensions.Logging;
using MonitoringService.API.gRPC.Protos.FlaggingRuleProto;
namespace InstrumentService.Infrastructure.gRPC.Clients
{
    public class FlaggingRuleGrpcClient(
        FlaggingRule.FlaggingRuleClient flaggingRuleClient,
        ILogger<FlaggingRuleGrpcClient> logger) : IFlaggingRuleGrpcClient
    {
        private readonly FlaggingRule.FlaggingRuleClient _flaggingRuleClient = flaggingRuleClient;

        private readonly ILogger<FlaggingRuleGrpcClient> _logger = logger;

        public async Task<List<FlaggingRuleDto>> GetFlaggingRulesByTestDefinitionIdAsync(int testDefinitionId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Loading GetFlaggingRulesByTestDefinitionIdAsync gRPC...");

            var request = new FlaggingRuleRequest
            {
                TestDefinitionId = testDefinitionId
            };

            var response = await _flaggingRuleClient.GetFlaggingRulesByTestDefinitionIdAsync(request, null, null, cancellationToken);

            var flaggingRules = MapToFlaggingRuleList(response.FlaggingRuleResponses);

            _logger.LogInformation("Loaded GetFlaggingRulesByTestDefinitionIdAsync gRPC successfully.");

            return flaggingRules;
        }

        private static List<FlaggingRuleDto> MapToFlaggingRuleList(RepeatedField<FlaggingRuleResponse> flaggingRuleResponses)
        {
            var flaggingRules = new List<FlaggingRuleDto>();
            flaggingRules.AddRange(flaggingRuleResponses.Select(f =>
                    {
                        var flaggingRule = f.Adapt<FlaggingRuleDto>();
                        flaggingRule.TestDefinitionDto = f.TestDefinitionResponse.Adapt<TestDefinitionDto>();
                        flaggingRule.FlaggingDefinitionDto = f.FlaggingDefinitionResponse.Adapt<FlaggingDefinitionDto>();
                        return flaggingRule;
                    }
                )
            );

            return flaggingRules;
        }
    }
}

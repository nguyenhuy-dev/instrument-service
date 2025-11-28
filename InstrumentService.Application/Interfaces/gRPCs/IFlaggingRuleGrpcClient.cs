using InstrumentService.Application.DTOs.gRPCs;
namespace InstrumentService.Application.Interfaces.gRPCs
{
    public interface IFlaggingRuleGrpcClient
    {
        Task<List<FlaggingRuleDto>> GetFlaggingRulesByTestDefinitionIdAsync(int testDefinitionId, CancellationToken cancellationToken);
    }
}

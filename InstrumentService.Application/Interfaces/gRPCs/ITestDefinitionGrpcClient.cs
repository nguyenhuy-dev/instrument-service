using InstrumentService.Application.DTOs.gRPCs;
namespace InstrumentService.Application.Interfaces.gRPCs
{
    public interface ITestDefinitionGrpcClient
    {
        Task<List<TestDefinitionDto>> GetAllTestDefinitions(CancellationToken cancellationToken);
    }
}

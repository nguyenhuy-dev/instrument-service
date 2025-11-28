using InstrumentService.Application.DTOs.gRPCs;
namespace InstrumentService.Application.Interfaces.gRPCs
{
    public interface ITestOrderGrpcClient
    {
        Task<TestOrderDto> GetTestOrderByIdAsync(Guid id, CancellationToken cancellationToken);
    }
}

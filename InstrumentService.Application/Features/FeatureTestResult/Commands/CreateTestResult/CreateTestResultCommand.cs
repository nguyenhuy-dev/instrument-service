using InstrumentService.Application.DTOs.gRPCs;
using InstrumentService.Application.Interfaces.Message;
namespace InstrumentService.Application.Features.FeatureTestResult.Commands.CreateTestResult
{
    public sealed record CreateTestResultCommand(Guid TestOrderId, Guid CreatedById) : ICommand<List<TestResultDto>>;
}

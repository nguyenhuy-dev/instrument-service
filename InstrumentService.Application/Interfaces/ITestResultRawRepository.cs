using InstrumentService.Domain.Entities;
namespace InstrumentService.Application.Interfaces
{
    public interface ITestResultRawRepository
    {
        Task<TestResultRaw> CreateTestResultAsync(TestResultRaw testResult, CancellationToken cancellationToken);
    }
}

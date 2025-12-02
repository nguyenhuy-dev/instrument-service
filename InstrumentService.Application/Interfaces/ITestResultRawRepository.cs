using InstrumentService.Domain.Entities;
namespace InstrumentService.Application.Interfaces
{
    public interface ITestResultRawRepository
    {
        Task<TestResultRaw> CreateTestResultAsync(TestResultRaw testResult, CancellationToken cancellationToken);

        Task<IEnumerable<TestResultRaw>> GetTestResultRawsByTestOrderIdAsync(Guid testOrderId, CancellationToken cancellationToken);
    }
}

using InstrumentService.Application.Interfaces;
using InstrumentService.Domain.Entities;
using InstrumentService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace InstrumentService.Infrastructure.Repositories
{
    public class TestResultRawRepository(InstrumentServiceDbContext dbContext) : ITestResultRawRepository
    {
        private readonly InstrumentServiceDbContext _dbContext = dbContext;

        public async Task<TestResultRaw> CreateTestResultAsync(TestResultRaw testResult, CancellationToken cancellationToken)
        {
            await _dbContext.TestResultRaws.AddAsync(testResult, cancellationToken);

            return testResult;
        }

        public async Task<IEnumerable<TestResultRaw>> GetTestResultRawsByTestOrderIdAsync(Guid testOrderId, CancellationToken cancellationToken)
        {
            return await _dbContext.TestResultRaws.AsNoTracking().Where(t => t.TestOrderId == testOrderId).ToListAsync(cancellationToken);
        }
    }
}

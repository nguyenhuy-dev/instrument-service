using InstrumentService.Application.Interfaces;
using InstrumentService.Infrastructure.Data;
namespace InstrumentService.Infrastructure.Repositories
{
    public class UnitOfWork(InstrumentServiceDbContext dbContext) : IUnitOfWork
    {
        private readonly InstrumentServiceDbContext _dbContext = dbContext;

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}

using InstrumentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace InstrumentService.Infrastructure.Data
{
    public class InstrumentServiceDbContext(DbContextOptions<InstrumentServiceDbContext> options) : DbContext(options)
    {
        public DbSet<TestResultRaw> TestResultRaws { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.HasDefaultSchema("public");
        }
    }
}

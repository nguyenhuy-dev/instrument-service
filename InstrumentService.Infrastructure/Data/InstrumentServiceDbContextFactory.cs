using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
namespace InstrumentService.Infrastructure.Data
{
    public class InstrumentServiceDbContextFactory : IDesignTimeDbContextFactory<InstrumentServiceDbContext>
    {
        public InstrumentServiceDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../InstrumentService.API"))
                .AddUserSecrets("6ee75de0-972f-4e04-a6bf-a8f3e2b4486d")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<InstrumentServiceDbContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new InstrumentServiceDbContext(optionsBuilder.Options);
        }
    }
}

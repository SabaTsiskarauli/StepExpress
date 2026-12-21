using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StepExpress.Infrastructure.Data
{
    public class StepExpressDbContextFactory : IDesignTimeDbContextFactory<StepExpressDbContext>
    {
        public StepExpressDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<StepExpressDbContext>();

            // Use the same connection string as the application
            var connectionString = "Server=SABA\\SQLEXPRESS01;Database=StepExpressDb;Trusted_Connection=true;TrustServerCertificate=true;";
            optionsBuilder.UseSqlServer(connectionString);

            return new StepExpressDbContext(optionsBuilder.Options);
        }
    }
}

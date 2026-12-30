using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EnterpriseDataHub.Data
{
    public class EnterpriseDataHubDbContextFactory
        : IDesignTimeDbContextFactory<EnterpriseDataHubDbContext>
    {
        public EnterpriseDataHubDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string connectionString =
                configuration.GetConnectionString("EnterpriseDataHubDB")
                ?? throw new InvalidOperationException(
                    "EnterpriseDataHubDB connection string is missing.");

            DbContextOptionsBuilder<EnterpriseDataHubDbContext> optionsBuilder =
                new DbContextOptionsBuilder<EnterpriseDataHubDbContext>();

            optionsBuilder.UseSqlServer(connectionString);

            return new EnterpriseDataHubDbContext(optionsBuilder.Options);
        }
    }
}
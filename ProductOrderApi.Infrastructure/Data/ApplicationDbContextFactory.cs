// Inside ProductOrderApi.Infrastructure/Data/ApplicationDbContextFactory.cs

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace ProductOrderApi.Infrastructure.Data
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            // 1. **Find the API Project Path** (where appsettings.json lives)
            // This navigates up from the Infrastructure bin folder (where the tool is running) 
            // and then finds the API folder. Adjust "ProductOrderApi.Api" if your folder name is different.
            var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
            const string absoluteApiPath = "C:\\Users\\ABRAHAM\\source\\repos\\ProductApi\\ProductOrderApi.Api";
            var configuration = new ConfigurationBuilder()
                .SetBasePath(absoluteApiPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environmentName}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            // 2. Configure DbContextOptions
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Could not find a connection string named 'DefaultConnection'.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            // NOTE: Replace UseSqlite with your actual provider!
            optionsBuilder.UseSqlite(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SwetcheCorporate.Infrastructure.Data;

public class SwetchDbContextFactory : IDesignTimeDbContextFactory<SwetchDbContext>
{
    public SwetchDbContext CreateDbContext(string[] args)
    {
        // Path to your Api project to find appsettings.json
        string path = Path.Combine(Directory.GetCurrentDirectory(), "../SwetcheCorporate.Api");

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(path)
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var builder = new DbContextOptionsBuilder<SwetchDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // Use Npgsql for Postgres
        builder.UseNpgsql(connectionString);

        return new SwetchDbContext(builder.Options);
    }
}
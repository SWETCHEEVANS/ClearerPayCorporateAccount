using System.Reflection;
using DbUp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace SwetcheCorporate.Infrastructure.Data
{
    public class DatabaseMigrator
    {
        private readonly string _connectionString;
        private readonly ILogger<DatabaseMigrator> _logger;

        public DatabaseMigrator(IConfiguration configuration, ILogger<DatabaseMigrator> logger)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(
                    nameof(configuration),
                    "Database connection string is missing."
                );
            _logger = logger;
        }

        public void RunMigrations()
        {
            _logger.LogInformation("DbUp: Initializing database migration pipeline...");

            // Ensure the database exists before applying migrations
            EnsureDatabase.For.PostgresqlDatabase(_connectionString);

            var upgrader = DeployChanges
                .To.PostgresqlDatabase(_connectionString)
                .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly()) // Loads SQL files embedded in this project
                .LogToNowhere() // We will handle logging or you can use .LogToConsole()
                .Build();

            var result = upgrader.PerformUpgrade();

            if (!result.Successful)
            {
                _logger.LogCritical(result.Error, "DbUp: Database migration failed!");
                throw new Exception(
                    "Database migration failed during application initialization.",
                    result.Error
                );
            }

            _logger.LogInformation("DbUp: All database schemas synchronized cleanly!");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void SeedClient(ModelBuilder modelBuilder)
        {
            // Example credentials for your local testing
            // AppId: "swetche_test_client_001"
            // AppKey: "test-secret-key-12345" (In reality, you'd hash this)
            string rawAppKey = "SWBCTESTKEY1234567890"; // This should be a securely generated key in production
            string appId = "SWBCTEST001";

            modelBuilder
                .Entity<Client>()
                .HasData(
                    new Client
                    {
                        Id = 1,
                        AppName = "Swetche Test Integration",
                        Description = "Internal client for testing purposes",
                        AppId = appId,
                        // This is a dummy hash - replace with a real BCrypt/SHA256 hash in production
                        AppKeyHash = BCrypt.Net.BCrypt.HashPassword(rawAppKey),
                        Status = "Active",
                        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    }
                );
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddClientTableAndSeeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "AppId", "AppKeyHash", "AppName", "CreatedAt", "Description", "LastUsedAt", "RefreshToken", "RefreshTokenExpiry", "Status" },
                values: new object[] { 10L, "SWBCTEST001", "$2a$11$.FMlD531OnCUGJgLRn3rgOx8JAuD4fLJ5qK9Cl.KBK6RBPYWonnJ.", "Swetche Test Integration", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Internal client for testing purposes", null, null, null, "Active" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "AppId", "AppKeyHash", "AppName", "CreatedAt", "Description", "LastUsedAt", "RefreshToken", "RefreshTokenExpiry", "Status" },
                values: new object[] { 1L, "SWBCTEST001", "$2a$11$313tZAPYJU58FG3NrBPMq.XrLxeoR1twXvAPIFHbfc7DCcAgyGTHa", "Swetche Test Integration", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Internal client for testing purposes", null, null, null, "Active" });
        }
    }
}

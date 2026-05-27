using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBusinessOpsTableTestDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$VK7whEOdTRuvdw5tu4PA7uJlDrN5cmGBExVWQ91UZ4iXMpQhsKWr.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$U08gbtAkIkUMK1yhJW/YQu97TQHAOjuQx.CK4PjH6FLYhDX4c0zum");
        }
    }
}

using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBusinessOpsPartnersSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Clients",
                table: "BusinessOpsPartners",
                type: "text",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]");

            migrationBuilder.AddColumn<string>(
                name: "LicenseDocument",
                table: "BusinessOpsPartners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LicenseName",
                table: "BusinessOpsPartners",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$/oyk5YcGA0u9HbLkoNZ7mufvEbP.HOnd6UQjADmuYQMhby2hypEPm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LicenseDocument",
                table: "BusinessOpsPartners");

            migrationBuilder.DropColumn(
                name: "LicenseName",
                table: "BusinessOpsPartners");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Clients",
                table: "BusinessOpsPartners",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$jpLQwD3b2EAcGs0PZFMciORVEuiNu3HftL0EW/1kxqE1zMCftDTL6");
        }
    }
}

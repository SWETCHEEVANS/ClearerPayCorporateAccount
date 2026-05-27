using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBusinessOpsPartnersSchemastaging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$zOG1icUwzG85cPMndF8CF.sZvKCHw.glj0UdTl.OgL4.z48epupc.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$/oyk5YcGA0u9HbLkoNZ7mufvEbP.HOnd6UQjADmuYQMhby2hypEPm");
        }
    }
}

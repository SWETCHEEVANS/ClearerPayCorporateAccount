using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RebuildBusinessTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Force the creation of the Businesses table from scratch
            migrationBuilder.CreateTable(
                name: "Businesses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SwetcheID = table.Column<string>(type: "character(10)", fixedLength: true, maxLength: 10, nullable: false),
                    BusinessName = table.Column<string>(type: "text", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "text", nullable: false),
                    EntityType = table.Column<string>(type: "text", nullable: false),
                    Activity = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Lga = table.Column<string>(type: "text", nullable: false),
                    IncorporationDate = table.Column<string>(type: "text", nullable: false), 
                    Status = table.Column<string>(type: "text", nullable: false),
                    RejectionReason = table.Column<string>(type: "text", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VirtualAccountNumber = table.Column<string>(type: "text", nullable: true),
                    VirtualAccountBank = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LegalBusinessName = table.Column<string>(type: "text", nullable: false),
                    LegalAddress = table.Column<string>(type: "text", nullable: false),
                    LegalCountry = table.Column<string>(type: "text", nullable: false),
                    LegalState = table.Column<string>(type: "text", nullable: false),
                    LegalCity = table.Column<string>(type: "text", nullable: false),
                    PostalCode = table.Column<string>(type: "text", nullable: false),
                    OpStatus = table.Column<string>(type: "text", nullable: true) // The new column included safely!
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Businesses", x => x.Id);
                });

            // 2. Re-apply the unique index on SwetcheID
            migrationBuilder.CreateIndex(
                name: "IX_Businesses_SwetcheID",
                table: "Businesses",
                column: "SwetcheID",
                unique: true);

            // 3. Keep your original client seed data update intact
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$it8ajlK5fpkfMqcbvRY2K.58b1VNqyhDPp/iKBVFXIisRUwVwDzjG");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop the entire table on a rollback path
            migrationBuilder.DropTable(
                name: "Businesses");

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$Re/mzWxZN43BLG9O/8b6Y.MCNr3/ZlkjXDcspLGFoy5QfgrpfymU6");
        }
    }
}
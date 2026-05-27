using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBusinessOpsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Recreate the entire BusinessOpsPartners table cleanly from scratch
            migrationBuilder.CreateTable(
                name: "BusinessOpsPartners",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SwetcheID = table.Column<string>(type: "text", nullable: false),
                    BusinessId = table.Column<string>(type: "text", nullable: false),
                    SourceOfFunds = table.Column<string>(type: "text", nullable: false),
                    RequireRegulatoryApproval = table.Column<string>(type: "text", nullable: false),
                    PurposeOfAccount = table.Column<string>(type: "text", nullable: false),
                    FundingMethodology = table.Column<string>(type: "text", nullable: false),
                    Clients = table.Column<List<string>>(type: "text[]", nullable: false), // Postgres native string array
                    CountryOfOperation = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    OpsPartners = table.Column<List<string>>(type: "text[]", nullable: false), // Postgres native string array
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessOpsPartners", x => x.Id);
                });

            // 2. Keep your original client seed data update intact
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$3TfvJ9B4d.ahQYRjl0t8v.FCcawnsk8MCYFTChwE5t1prnjoJH5YG");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessOpsPartners");

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$it8ajlK5fpkfMqcbvRY2K.58b1VNqyhDPp/iKBVFXIisRUwVwDzjG");
        }
    }
}
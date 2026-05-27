using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWalletAndStakeholderTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OpStatus",
                table: "Businesses");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Businesses",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "KYBStage",
                table: "Businesses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "KYBStatus",
                table: "Businesses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryOfResidence",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncoprationDate",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncoprationDocs",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncorporationOfCountry",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProofofAddress",
                table: "BusinessDirector",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RegNumber",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZipCode",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrencyCode",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IntermediaryBank",
                table: "Beneficiaries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IntermediarySWIFTCode",
                table: "Beneficiaries",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WalletCreationManager",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SwetcheID = table.Column<string>(type: "text", nullable: false),
                    RegNumber = table.Column<string>(type: "text", nullable: false),
                    CurrencyCode = table.Column<string>(type: "text", nullable: false),
                    WalletType = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReviewedBy = table.Column<string>(type: "text", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Remark = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletCreationManager", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$sWLVA08azOKsdGnrRjAXPO14SbpH44KfcYgzT5TkqMqlpfAfXcVai");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WalletCreationManager");

            migrationBuilder.DropColumn(
                name: "KYBStage",
                table: "Businesses");

            migrationBuilder.DropColumn(
                name: "KYBStatus",
                table: "Businesses");

            migrationBuilder.DropColumn(
                name: "City",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "CountryOfResidence",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "IncoprationDate",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "IncoprationDocs",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "IncorporationOfCountry",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "Nationality",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "ProofofAddress",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "RegNumber",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "State",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "ZipCode",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "CurrencyCode",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "IntermediaryBank",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "IntermediarySWIFTCode",
                table: "Beneficiaries");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Businesses",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OpStatus",
                table: "Businesses",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$CEpjeGj.9Bofk67AopP92ekrOg/2jkZ6DEtVhPEtmffmZecBiCfaO");
        }
    }
}

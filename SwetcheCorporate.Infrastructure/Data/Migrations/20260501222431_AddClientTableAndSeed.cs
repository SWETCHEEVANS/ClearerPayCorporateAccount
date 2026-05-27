using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddClientTableAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountNumber",
                table: "PayoutMgrs");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "PayoutMgrs");

            migrationBuilder.DropColumn(
                name: "BeneficiaryAccount",
                table: "PayoutMgrs");

            migrationBuilder.DropColumn(
                name: "BeneficiaryBankName",
                table: "PayoutMgrs");

            migrationBuilder.DropColumn(
                name: "BeneficiaryName",
                table: "PayoutMgrs");

            migrationBuilder.DropColumn(
                name: "CurrencyCode",
                table: "PayoutMgrs");

            migrationBuilder.DropColumn(
                name: "Narration",
                table: "PayoutMgrs");

            migrationBuilder.RenameColumn(
                name: "TransactionReference",
                table: "PayoutMgrs",
                newName: "TransactionId");

            migrationBuilder.RenameColumn(
                name: "SwetcheID",
                table: "PayoutMgrs",
                newName: "PayoutType");

            migrationBuilder.AddColumn<string>(
                name: "BankCode",
                table: "WalletAccounts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoutingCode",
                table: "WalletAccounts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SwiftCode",
                table: "WalletAccounts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                table: "PayoutMgrs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestedBy",
                table: "PayoutMgrs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ABACode",
                table: "Beneficiaries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BeneficiaryAlias",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BeneficiaryType",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DialCode",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Beneficiaries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Iban",
                table: "Beneficiaries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Beneficiaries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RoutingCode",
                table: "Beneficiaries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SwiftCode",
                table: "Beneficiaries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxId",
                table: "Beneficiaries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Beneficiaries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExternalPayouts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SwetcheID = table.Column<string>(type: "text", nullable: false),
                    SourceWalletAccount = table.Column<string>(type: "text", nullable: false),
                    beneficiary = table.Column<string>(type: "text", nullable: false),
                    beneficiary_details = table.Column<string>(type: "text", nullable: false),
                    amount = table.Column<int>(type: "integer", nullable: false),
                    currency = table.Column<string>(type: "text", nullable: false),
                    holding_currency = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    charge_type = table.Column<string>(type: "text", nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: false),
                    reference_id = table.Column<string>(type: "text", nullable: false),
                    transaction_description = table.Column<string>(type: "text", nullable: false),
                    statement_descriptor = table.Column<string>(type: "text", nullable: false),
                    quote = table.Column<string>(type: "text", nullable: false),
                    on_behalf_of = table.Column<string>(type: "text", nullable: false),
                    TotalDebitAmount = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalPayouts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalReferences",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SwetcheID = table.Column<string>(type: "text", nullable: false),
                    BusinessId = table.Column<string>(type: "text", nullable: false),
                    ServiceProvider = table.Column<string>(type: "text", nullable: false),
                    ExternalId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalReferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocalPayoutMgrs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SwetcheID = table.Column<string>(type: "text", nullable: false),
                    SourceWalletAccount = table.Column<string>(type: "text", nullable: false),
                    CurrencyCode = table.Column<string>(type: "text", nullable: false),
                    BeneficiaryName = table.Column<string>(type: "text", nullable: false),
                    BeneficiaryAccountNumber = table.Column<string>(type: "text", nullable: false),
                    BeneficiaryBankName = table.Column<string>(type: "text", nullable: false),
                    Narration = table.Column<string>(type: "text", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    ServiceFee = table.Column<decimal>(type: "numeric", nullable: false),
                    TotalDebitAmount = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalPayoutMgrs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "AppId", "AppKeyHash", "AppName", "CreatedAt", "Description", "LastUsedAt", "RefreshToken", "RefreshTokenExpiry", "Status" },
                values: new object[] { 1L, "SWBCTEST001", "$2a$11$313tZAPYJU58FG3NrBPMq.XrLxeoR1twXvAPIFHbfc7DCcAgyGTHa", "Swetche Test Integration", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Internal client for testing purposes", null, null, null, "Active" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExternalPayouts");

            migrationBuilder.DropTable(
                name: "ExternalReferences");

            migrationBuilder.DropTable(
                name: "LocalPayoutMgrs");

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DropColumn(
                name: "BankCode",
                table: "WalletAccounts");

            migrationBuilder.DropColumn(
                name: "RoutingCode",
                table: "WalletAccounts");

            migrationBuilder.DropColumn(
                name: "SwiftCode",
                table: "WalletAccounts");

            migrationBuilder.DropColumn(
                name: "Remark",
                table: "PayoutMgrs");

            migrationBuilder.DropColumn(
                name: "RequestedBy",
                table: "PayoutMgrs");

            migrationBuilder.DropColumn(
                name: "ABACode",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "BeneficiaryAlias",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "BeneficiaryType",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "DialCode",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "Iban",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "RoutingCode",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "SwiftCode",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "TaxId",
                table: "Beneficiaries");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Beneficiaries");

            migrationBuilder.RenameColumn(
                name: "TransactionId",
                table: "PayoutMgrs",
                newName: "TransactionReference");

            migrationBuilder.RenameColumn(
                name: "PayoutType",
                table: "PayoutMgrs",
                newName: "SwetcheID");

            migrationBuilder.AddColumn<string>(
                name: "AccountNumber",
                table: "PayoutMgrs",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "PayoutMgrs",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "BeneficiaryAccount",
                table: "PayoutMgrs",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BeneficiaryBankName",
                table: "PayoutMgrs",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BeneficiaryName",
                table: "PayoutMgrs",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrencyCode",
                table: "PayoutMgrs",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Narration",
                table: "PayoutMgrs",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}

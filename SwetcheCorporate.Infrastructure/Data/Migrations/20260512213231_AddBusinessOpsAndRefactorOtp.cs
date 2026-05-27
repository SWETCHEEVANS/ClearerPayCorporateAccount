using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessOpsAndRefactorOtp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResidentialAddress",
                table: "BusinessDirector");

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "Businesses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RequireRegulatoryApproval",
                table: "Businesses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SourceOfFunds",
                table: "Businesses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShareholderType",
                table: "BusinessDirector",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BusinessOpsPartners",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SwetcheID = table.Column<string>(type: "text", nullable: false),
                    BusinessId = table.Column<string>(type: "text", nullable: false),
                    CountryOfOperation = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    OpsPartners = table.Column<List<string>>(type: "text[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessOpsPartners", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$G4z1kviFdCk5PVjoz0St1O1EZK9.IKv22KnZQP1WhlGKHakqUqH4e");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessOpsPartners");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Businesses");

            migrationBuilder.DropColumn(
                name: "RequireRegulatoryApproval",
                table: "Businesses");

            migrationBuilder.DropColumn(
                name: "SourceOfFunds",
                table: "Businesses");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "BusinessDirector");

            migrationBuilder.DropColumn(
                name: "ShareholderType",
                table: "BusinessDirector");

            migrationBuilder.AddColumn<string>(
                name: "ResidentialAddress",
                table: "BusinessDirector",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$k2.zxQBud..ubgJ.jxQ9z.v/rjdSCVtpQF.eqUTfD9d8gxwwrclay");
        }
    }
}

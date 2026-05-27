using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBusinessTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "state",
                table: "Businesses",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "lga",
                table: "Businesses",
                newName: "Lga");

            migrationBuilder.RenameColumn(
                name: "city",
                table: "Businesses",
                newName: "City");

            migrationBuilder.RenameColumn(
                name: "address",
                table: "Businesses",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "activity",
                table: "Businesses",
                newName: "Activity");

            migrationBuilder.RenameColumn(
                name: "type_of_entity",
                table: "Businesses",
                newName: "IncorporationDate");

            migrationBuilder.AddColumn<string>(
                name: "EntityType",
                table: "Businesses",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntityType",
                table: "Businesses");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "Businesses",
                newName: "state");

            migrationBuilder.RenameColumn(
                name: "Lga",
                table: "Businesses",
                newName: "lga");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Businesses",
                newName: "city");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Businesses",
                newName: "address");

            migrationBuilder.RenameColumn(
                name: "Activity",
                table: "Businesses",
                newName: "activity");

            migrationBuilder.RenameColumn(
                name: "IncorporationDate",
                table: "Businesses",
                newName: "type_of_entity");
        }
    }
}

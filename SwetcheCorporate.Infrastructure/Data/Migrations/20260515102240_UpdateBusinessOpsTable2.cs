using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwetcheCorporate.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBusinessOpsTable2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$U08gbtAkIkUMK1yhJW/YQu97TQHAOjuQx.CK4PjH6FLYhDX4c0zum");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1L,
                column: "AppKeyHash",
                value: "$2a$11$3TfvJ9B4d.ahQYRjl0t8v.FCcawnsk8MCYFTChwE5t1prnjoJH5YG");
        }
    }
}

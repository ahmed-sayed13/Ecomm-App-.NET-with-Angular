using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomm.Infrasttucture.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedPhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Photos",
                columns: new[] { "Id", "IamgName", "ProductId" },
                values: new object[] { 1, "Test", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}

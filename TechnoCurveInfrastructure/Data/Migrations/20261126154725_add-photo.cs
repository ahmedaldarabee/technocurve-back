using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechnoCurveInfrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class addphoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "photos",
                columns: new[] { "Id", "ImgName", "productId" },
                values: new object[] { 3, "test-photo", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "photos",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}

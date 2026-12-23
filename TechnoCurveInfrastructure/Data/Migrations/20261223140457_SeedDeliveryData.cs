using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechnoCurveInfrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedDeliveryData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DeliveryWays",
                columns: new[] { "Id", "DeliveryTime", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "take one weak", "best store in the world.", "Ahmed Al Darabee", 122m },
                    { 2, "take one to two weak", "best store in the world.", "Ahmed Al Darabee", 182m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DeliveryWays",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DeliveryWays",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}

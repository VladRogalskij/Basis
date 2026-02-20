using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Basis.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionToShopItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ShopItems",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "ShopItems",
                columns: new[] { "Id", "Description", "Name", "Price", "Type" },
                values: new object[] { 1, "Полностью восстанавливает все жизни", "Восстановить сердца", 20, "Heart" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 18, 16, 18, 37, 564, DateTimeKind.Utc).AddTicks(5463));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "Description",
                table: "ShopItems");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 18, 1, 28, 28, 935, DateTimeKind.Utc).AddTicks(917));
        }
    }
}

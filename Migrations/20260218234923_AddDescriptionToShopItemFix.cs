using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Basis.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionToShopItemFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "Повністю відновлює всі життя", "Відновити серця", 100 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 18, 23, 49, 23, 177, DateTimeKind.Utc).AddTicks(8181));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "Полностью восстанавливает все жизни", "Восстановить сердца", 20 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 18, 16, 18, 37, 564, DateTimeKind.Utc).AddTicks(5463));
        }
    }
}

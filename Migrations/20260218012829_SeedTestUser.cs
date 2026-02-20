using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Basis.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "UserStats",
                columns: new[] { "Id", "Coins", "CurrentHearts", "Level", "MaxHearts", "TotalCorrectAnswers", "TotalWrongAnswers", "UserId" },
                values: new object[] { 1, 0, 5, 1, 5, 0, 0, 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Email", "PasswordHash" },
                values: new object[] { new DateTime(2026, 2, 18, 1, 28, 28, 935, DateTimeKind.Utc).AddTicks(917), "test@test.com", "temp" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserStats",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Email", "PasswordHash" },
                values: new object[] { new DateTime(2026, 2, 18, 1, 23, 3, 874, DateTimeKind.Utc).AddTicks(7519), "testemail@gmail.com", "AQAAAAIAAYagAAAAEOf1G/Xz8Z9k+J8Yv4tPqV6F5L6X/Xp+Xp+Xp+Xp+Xp+Xp==" });
        }
    }
}

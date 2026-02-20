using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Basis.Migrations
{
    /// <inheritdoc />
    public partial class SeedQuizData2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "PasswordHash" },
                values: new object[] { 1, new DateTime(2026, 2, 18, 1, 23, 3, 874, DateTimeKind.Utc).AddTicks(7519), "testemail@gmail.com", "TestUser", "AQAAAAIAAYagAAAAEOf1G/Xz8Z9k+J8Yv4tPqV6F5L6X/Xp+Xp+Xp+Xp+Xp+Xp==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}

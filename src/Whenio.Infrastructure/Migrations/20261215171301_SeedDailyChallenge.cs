using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Whenio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDailyChallenge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "game",
                table: "challenges",
                columns: new[] { "id", "daily", "frame_second", "frame_url", "title" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), true, 10, "https://example.com/daily-challenge-frame", "Daily Challenge" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "game",
                table: "challenges",
                keyColumn: "id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));
        }
    }
}

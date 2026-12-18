using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Whenio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveHasData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "game",
                table: "challenges",
                keyColumn: "id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "game",
                table: "challenges",
                columns: new[] { "id", "daily", "frame_id", "frame_second", "title" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), true, new Guid("019470a4-7b2c-7d8e-9f1a-2b3c4d5e6f7a"), 10, "Daily Challenge" });
        }
    }
}

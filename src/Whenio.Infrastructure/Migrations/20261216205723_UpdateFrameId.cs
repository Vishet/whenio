using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Whenio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFrameId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "frame_url",
                schema: "game",
                table: "challenges");

            migrationBuilder.AddColumn<Guid>(
                name: "frame_id",
                schema: "game",
                table: "challenges",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                schema: "game",
                table: "challenges",
                keyColumn: "id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "frame_id",
                value: new Guid("019470a4-7b2c-7d8e-9f1a-2b3c4d5e6f7a"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "frame_id",
                schema: "game",
                table: "challenges");

            migrationBuilder.AddColumn<string>(
                name: "frame_url",
                schema: "game",
                table: "challenges",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                schema: "game",
                table: "challenges",
                keyColumn: "id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "frame_url",
                value: "https://example.com/daily-challenge-frame");
        }
    }
}

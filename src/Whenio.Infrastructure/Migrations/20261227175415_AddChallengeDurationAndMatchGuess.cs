using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Whenio.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddChallengeDurationAndMatchGuess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "challenge_id",
                schema: "game",
                table: "matches",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "guessed_second",
                schema: "game",
                table: "matches",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "duration_seconds",
                schema: "game",
                table: "challenges",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_matches_challenge_id",
                schema: "game",
                table: "matches",
                column: "challenge_id");

            migrationBuilder.CreateIndex(
                name: "ix_matches_player_id_challenge_id",
                schema: "game",
                table: "matches",
                columns: new[] { "player_id", "challenge_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_matches_challenges_challenge_id",
                schema: "game",
                table: "matches",
                column: "challenge_id",
                principalSchema: "game",
                principalTable: "challenges",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_matches_challenges_challenge_id",
                schema: "game",
                table: "matches");

            migrationBuilder.DropIndex(
                name: "ix_matches_challenge_id",
                schema: "game",
                table: "matches");

            migrationBuilder.DropIndex(
                name: "ix_matches_player_id_challenge_id",
                schema: "game",
                table: "matches");

            migrationBuilder.DropColumn(
                name: "challenge_id",
                schema: "game",
                table: "matches");

            migrationBuilder.DropColumn(
                name: "guessed_second",
                schema: "game",
                table: "matches");

            migrationBuilder.DropColumn(
                name: "duration_seconds",
                schema: "game",
                table: "challenges");
        }
    }
}

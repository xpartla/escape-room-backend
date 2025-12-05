using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Game.API.Migrations
{
    /// <inheritdoc />
    public partial class LeaderboardRedesign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionPlayers_Leaderboards_LeaderboardId",
                table: "SessionPlayers");

            migrationBuilder.DropIndex(
                name: "IX_SessionPlayers_LeaderboardId",
                table: "SessionPlayers");

            migrationBuilder.DropColumn(
                name: "LeaderboardId",
                table: "SessionPlayers");

            migrationBuilder.RenameColumn(
                name: "Time",
                table: "Leaderboards",
                newName: "TotalTime");

            migrationBuilder.RenameColumn(
                name: "TeamId",
                table: "Leaderboards",
                newName: "SessionId");

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "Leaderboards",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "TeamName",
                table: "Leaderboards",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Leaderboards_SessionId",
                table: "Leaderboards",
                column: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Leaderboards_Sessions_SessionId",
                table: "Leaderboards",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Leaderboards_Sessions_SessionId",
                table: "Leaderboards");

            migrationBuilder.DropIndex(
                name: "IX_Leaderboards_SessionId",
                table: "Leaderboards");

            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "Leaderboards");

            migrationBuilder.DropColumn(
                name: "TeamName",
                table: "Leaderboards");

            migrationBuilder.RenameColumn(
                name: "TotalTime",
                table: "Leaderboards",
                newName: "Time");

            migrationBuilder.RenameColumn(
                name: "SessionId",
                table: "Leaderboards",
                newName: "TeamId");

            migrationBuilder.AddColumn<int>(
                name: "LeaderboardId",
                table: "SessionPlayers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SessionPlayers_LeaderboardId",
                table: "SessionPlayers",
                column: "LeaderboardId");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionPlayers_Leaderboards_LeaderboardId",
                table: "SessionPlayers",
                column: "LeaderboardId",
                principalTable: "Leaderboards",
                principalColumn: "Id");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Game.API.Migrations
{
    /// <inheritdoc />
    public partial class LeaderboardUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LeaderboardId",
                table: "SessionPlayers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Leaderboards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TeamId = table.Column<int>(type: "integer", nullable: false),
                    Time = table.Column<TimeSpan>(type: "interval", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leaderboards", x => x.Id);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionPlayers_Leaderboards_LeaderboardId",
                table: "SessionPlayers");

            migrationBuilder.DropTable(
                name: "Leaderboards");

            migrationBuilder.DropIndex(
                name: "IX_SessionPlayers_LeaderboardId",
                table: "SessionPlayers");

            migrationBuilder.DropColumn(
                name: "LeaderboardId",
                table: "SessionPlayers");
        }
    }
}

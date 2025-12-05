using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Game.API.Migrations
{
    /// <inheritdoc />
    public partial class ForeignKeysAddition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TaskProgresses_SessionId",
                table: "TaskProgresses",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionPlayers_PlayerId",
                table: "SessionPlayers",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionPlayers_SessionId",
                table: "SessionPlayers",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerStates_PlayerId",
                table: "PlayerStates",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerStates_SessionId",
                table: "PlayerStates",
                column: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerStates_Players_PlayerId",
                table: "PlayerStates",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerStates_Sessions_SessionId",
                table: "PlayerStates",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SessionPlayers_Players_PlayerId",
                table: "SessionPlayers",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SessionPlayers_Sessions_SessionId",
                table: "SessionPlayers",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskProgresses_Sessions_SessionId",
                table: "TaskProgresses",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlayerStates_Players_PlayerId",
                table: "PlayerStates");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerStates_Sessions_SessionId",
                table: "PlayerStates");

            migrationBuilder.DropForeignKey(
                name: "FK_SessionPlayers_Players_PlayerId",
                table: "SessionPlayers");

            migrationBuilder.DropForeignKey(
                name: "FK_SessionPlayers_Sessions_SessionId",
                table: "SessionPlayers");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskProgresses_Sessions_SessionId",
                table: "TaskProgresses");

            migrationBuilder.DropIndex(
                name: "IX_TaskProgresses_SessionId",
                table: "TaskProgresses");

            migrationBuilder.DropIndex(
                name: "IX_SessionPlayers_PlayerId",
                table: "SessionPlayers");

            migrationBuilder.DropIndex(
                name: "IX_SessionPlayers_SessionId",
                table: "SessionPlayers");

            migrationBuilder.DropIndex(
                name: "IX_PlayerStates_PlayerId",
                table: "PlayerStates");

            migrationBuilder.DropIndex(
                name: "IX_PlayerStates_SessionId",
                table: "PlayerStates");
        }
    }
}

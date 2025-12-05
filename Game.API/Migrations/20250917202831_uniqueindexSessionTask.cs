using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Game.API.Migrations
{
    /// <inheritdoc />
    public partial class uniqueindexSessionTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SessionTasks_SessionId",
                table: "SessionTasks");

            migrationBuilder.CreateIndex(
                name: "IX_SessionTasks_SessionId_TaskId",
                table: "SessionTasks",
                columns: new[] { "SessionId", "TaskId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SessionTasks_SessionId_TaskId",
                table: "SessionTasks");

            migrationBuilder.CreateIndex(
                name: "IX_SessionTasks_SessionId",
                table: "SessionTasks",
                column: "SessionId");
        }
    }
}

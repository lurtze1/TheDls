using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheDls.Server.Migrations
{
    /// <inheritdoc />
    public partial class Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Wordles_UserId_TimeAchieved",
                table: "Wordles");

            migrationBuilder.DropIndex(
                name: "IX_Scrandles_UserId_TimeAchieved",
                table: "Scrandles");

            migrationBuilder.CreateIndex(
                name: "IX_Wordles_UserId",
                table: "Wordles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Scrandles_UserId",
                table: "Scrandles",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Wordles_UserId",
                table: "Wordles");

            migrationBuilder.DropIndex(
                name: "IX_Scrandles_UserId",
                table: "Scrandles");

            migrationBuilder.CreateIndex(
                name: "IX_Wordles_UserId_TimeAchieved",
                table: "Wordles",
                columns: new[] { "UserId", "TimeAchieved" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Scrandles_UserId_TimeAchieved",
                table: "Scrandles",
                columns: new[] { "UserId", "TimeAchieved" },
                unique: true);
        }
    }
}

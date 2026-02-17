using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheDls.Server.Migrations
{
    /// <inheritdoc />
    public partial class RefactorWordleScore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Wordles_TimeAchieved",
                table: "Wordles");

            migrationBuilder.DropIndex(
                name: "IX_Scrandles_TimeAchieved",
                table: "Scrandles");

            migrationBuilder.DropColumn(
                name: "WordOfTheDay",
                table: "Wordles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WordOfTheDay",
                table: "Wordles",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wordles_TimeAchieved",
                table: "Wordles",
                column: "TimeAchieved",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Scrandles_TimeAchieved",
                table: "Scrandles",
                column: "TimeAchieved",
                unique: true);
        }
    }
}

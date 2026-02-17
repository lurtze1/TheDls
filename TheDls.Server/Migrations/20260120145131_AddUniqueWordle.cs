using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheDls.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueWordle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Wordles_TimeAchieved",
                table: "Wordles",
                column: "TimeAchieved",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Wordles_TimeAchieved",
                table: "Wordles");
        }
    }
}

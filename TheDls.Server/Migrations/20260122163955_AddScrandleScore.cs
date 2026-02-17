using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheDls.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddScrandleScore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Scrandles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    ResultGrid = table.Column<string>(type: "text", nullable: true),
                    TimeAchieved = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Enjoyed = table.Column<bool>(type: "boolean", nullable: false),
                    Beatable = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scrandles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Scrandles_TimeAchieved",
                table: "Scrandles",
                column: "TimeAchieved",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Scrandles");
        }
    }
}

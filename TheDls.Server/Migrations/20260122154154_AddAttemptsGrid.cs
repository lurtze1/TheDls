using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheDls.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddAttemptsGrid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WordOfTheDay",
                table: "Wordles",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "AttemptsGrid",
                table: "Wordles",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttemptsGrid",
                table: "Wordles");

            migrationBuilder.AlterColumn<string>(
                name: "WordOfTheDay",
                table: "Wordles",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}

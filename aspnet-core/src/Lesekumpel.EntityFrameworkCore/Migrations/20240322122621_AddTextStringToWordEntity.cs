using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lesekumpel.Migrations
{
    /// <inheritdoc />
    public partial class AddTextStringToWordEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TextString",
                table: "AppWords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TextString",
                table: "AppWords");
        }
    }
}

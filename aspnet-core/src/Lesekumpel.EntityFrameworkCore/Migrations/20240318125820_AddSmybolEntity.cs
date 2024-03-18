using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lesekumpel.Migrations
{
    /// <inheritdoc />
    public partial class AddSmybolEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSymbols",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Characters = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SymbolGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousSymbol = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSymbols", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSymbols");
        }
    }
}

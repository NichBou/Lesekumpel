using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lesekumpel.Migrations
{
    /// <inheritdoc />
    public partial class AddAllEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSchoolYears",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSchoolYears", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppStudents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QRCodeIdentifier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolClass = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppStudents_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppSymbolGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousSymbolGroup = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSymbolGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppTeachers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SchoolClass = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppTeachers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppTeachers_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppWords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SyllablesCount = table.Column<int>(type: "int", nullable: false),
                    SoundFilename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PictureFilename = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppWords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppSchoolClasses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolYear = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSchoolClasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSchoolClasses_AppSchoolYears_SchoolYear",
                        column: x => x.SchoolYear,
                        principalTable: "AppSchoolYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppSymbolResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Student = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Symbol = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DifficultyLevel = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSymbolResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSymbolResults_AppStudents_Student",
                        column: x => x.Student,
                        principalTable: "AppStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppSelectedWords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Result = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Word = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PositionCorrect = table.Column<bool>(type: "bit", nullable: true),
                    SyllablesCorrect = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSelectedWords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSelectedWords_AppSymbolResults_Result",
                        column: x => x.Result,
                        principalTable: "AppSymbolResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppSelectedWords_AppWords_Word",
                        column: x => x.Word,
                        principalTable: "AppWords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppSymbols_PreviousSymbol",
                table: "AppSymbols",
                column: "PreviousSymbol");

            migrationBuilder.CreateIndex(
                name: "IX_AppSymbols_SymbolGroupId",
                table: "AppSymbols",
                column: "SymbolGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSchoolClasses_SchoolYear",
                table: "AppSchoolClasses",
                column: "SchoolYear");

            migrationBuilder.CreateIndex(
                name: "IX_AppSelectedWords_Result",
                table: "AppSelectedWords",
                column: "Result");

            migrationBuilder.CreateIndex(
                name: "IX_AppSelectedWords_Word",
                table: "AppSelectedWords",
                column: "Word");

            migrationBuilder.CreateIndex(
                name: "IX_AppStudents_UserId",
                table: "AppStudents",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSymbolResults_Student",
                table: "AppSymbolResults",
                column: "Student");

            migrationBuilder.CreateIndex(
                name: "IX_AppTeachers_UserId",
                table: "AppTeachers",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppSymbols_AppSymbolGroups_SymbolGroupId",
                table: "AppSymbols",
                column: "SymbolGroupId",
                principalTable: "AppSymbolGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSymbols_AppSymbols_PreviousSymbol",
                table: "AppSymbols",
                column: "PreviousSymbol",
                principalTable: "AppSymbols",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppSymbols_AppSymbolGroups_SymbolGroupId",
                table: "AppSymbols");

            migrationBuilder.DropForeignKey(
                name: "FK_AppSymbols_AppSymbols_PreviousSymbol",
                table: "AppSymbols");

            migrationBuilder.DropTable(
                name: "AppSchoolClasses");

            migrationBuilder.DropTable(
                name: "AppSelectedWords");

            migrationBuilder.DropTable(
                name: "AppSymbolGroups");

            migrationBuilder.DropTable(
                name: "AppTeachers");

            migrationBuilder.DropTable(
                name: "AppSchoolYears");

            migrationBuilder.DropTable(
                name: "AppSymbolResults");

            migrationBuilder.DropTable(
                name: "AppWords");

            migrationBuilder.DropTable(
                name: "AppStudents");

            migrationBuilder.DropIndex(
                name: "IX_AppSymbols_PreviousSymbol",
                table: "AppSymbols");

            migrationBuilder.DropIndex(
                name: "IX_AppSymbols_SymbolGroupId",
                table: "AppSymbols");
        }
    }
}

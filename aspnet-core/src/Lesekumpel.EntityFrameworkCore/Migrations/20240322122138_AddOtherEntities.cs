using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lesekumpel.Migrations
{
    /// <inheritdoc />
    public partial class AddOtherEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Words",
                table: "Words");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Teachers",
                table: "Teachers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SymbolResults",
                table: "SymbolResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Students",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SelectedWords",
                table: "SelectedWords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SchoolYears",
                table: "SchoolYears");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SchoolClasses",
                table: "SchoolClasses");

            migrationBuilder.RenameTable(
                name: "Words",
                newName: "AppWords");

            migrationBuilder.RenameTable(
                name: "Teachers",
                newName: "AppTeachers");

            migrationBuilder.RenameTable(
                name: "SymbolResults",
                newName: "AppSymbolResults");

            migrationBuilder.RenameTable(
                name: "Students",
                newName: "AppStudents");

            migrationBuilder.RenameTable(
                name: "SelectedWords",
                newName: "AppSelectedWords");

            migrationBuilder.RenameTable(
                name: "SchoolYears",
                newName: "AppSchoolYears");

            migrationBuilder.RenameTable(
                name: "SchoolClasses",
                newName: "AppSchoolClasses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppWords",
                table: "AppWords",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppTeachers",
                table: "AppTeachers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppSymbolResults",
                table: "AppSymbolResults",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppStudents",
                table: "AppStudents",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppSelectedWords",
                table: "AppSelectedWords",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppSchoolYears",
                table: "AppSchoolYears",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppSchoolClasses",
                table: "AppSchoolClasses",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AppTeachers_UserId",
                table: "AppTeachers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSymbolResults_Student",
                table: "AppSymbolResults",
                column: "Student");

            migrationBuilder.CreateIndex(
                name: "IX_AppStudents_UserId",
                table: "AppStudents",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSelectedWords_Result",
                table: "AppSelectedWords",
                column: "Result");

            migrationBuilder.CreateIndex(
                name: "IX_AppSelectedWords_Word",
                table: "AppSelectedWords",
                column: "Word");

            migrationBuilder.CreateIndex(
                name: "IX_AppSchoolClasses_SchoolYear",
                table: "AppSchoolClasses",
                column: "SchoolYear");

            migrationBuilder.AddForeignKey(
                name: "FK_AppSchoolClasses_AppSchoolYears_SchoolYear",
                table: "AppSchoolClasses",
                column: "SchoolYear",
                principalTable: "AppSchoolYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSelectedWords_AppSymbolResults_Result",
                table: "AppSelectedWords",
                column: "Result",
                principalTable: "AppSymbolResults",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSelectedWords_AppWords_Word",
                table: "AppSelectedWords",
                column: "Word",
                principalTable: "AppWords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppStudents_AbpUsers_UserId",
                table: "AppStudents",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppSymbolResults_AppStudents_Student",
                table: "AppSymbolResults",
                column: "Student",
                principalTable: "AppStudents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppTeachers_AbpUsers_UserId",
                table: "AppTeachers",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppSchoolClasses_AppSchoolYears_SchoolYear",
                table: "AppSchoolClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_AppSelectedWords_AppSymbolResults_Result",
                table: "AppSelectedWords");

            migrationBuilder.DropForeignKey(
                name: "FK_AppSelectedWords_AppWords_Word",
                table: "AppSelectedWords");

            migrationBuilder.DropForeignKey(
                name: "FK_AppStudents_AbpUsers_UserId",
                table: "AppStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_AppSymbolResults_AppStudents_Student",
                table: "AppSymbolResults");

            migrationBuilder.DropForeignKey(
                name: "FK_AppTeachers_AbpUsers_UserId",
                table: "AppTeachers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppWords",
                table: "AppWords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppTeachers",
                table: "AppTeachers");

            migrationBuilder.DropIndex(
                name: "IX_AppTeachers_UserId",
                table: "AppTeachers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppSymbolResults",
                table: "AppSymbolResults");

            migrationBuilder.DropIndex(
                name: "IX_AppSymbolResults_Student",
                table: "AppSymbolResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppStudents",
                table: "AppStudents");

            migrationBuilder.DropIndex(
                name: "IX_AppStudents_UserId",
                table: "AppStudents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppSelectedWords",
                table: "AppSelectedWords");

            migrationBuilder.DropIndex(
                name: "IX_AppSelectedWords_Result",
                table: "AppSelectedWords");

            migrationBuilder.DropIndex(
                name: "IX_AppSelectedWords_Word",
                table: "AppSelectedWords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppSchoolYears",
                table: "AppSchoolYears");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppSchoolClasses",
                table: "AppSchoolClasses");

            migrationBuilder.DropIndex(
                name: "IX_AppSchoolClasses_SchoolYear",
                table: "AppSchoolClasses");

            migrationBuilder.RenameTable(
                name: "AppWords",
                newName: "Words");

            migrationBuilder.RenameTable(
                name: "AppTeachers",
                newName: "Teachers");

            migrationBuilder.RenameTable(
                name: "AppSymbolResults",
                newName: "SymbolResults");

            migrationBuilder.RenameTable(
                name: "AppStudents",
                newName: "Students");

            migrationBuilder.RenameTable(
                name: "AppSelectedWords",
                newName: "SelectedWords");

            migrationBuilder.RenameTable(
                name: "AppSchoolYears",
                newName: "SchoolYears");

            migrationBuilder.RenameTable(
                name: "AppSchoolClasses",
                newName: "SchoolClasses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Words",
                table: "Words",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Teachers",
                table: "Teachers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SymbolResults",
                table: "SymbolResults",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Students",
                table: "Students",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SelectedWords",
                table: "SelectedWords",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SchoolYears",
                table: "SchoolYears",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SchoolClasses",
                table: "SchoolClasses",
                column: "Id");
        }
    }
}

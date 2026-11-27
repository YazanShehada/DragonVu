using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DragonVu.Migrations
{
    /// <inheritdoc />
    public partial class AddCollegeToSubjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CollegeId",
                table: "subjects",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_subjects_CollegeId",
                table: "subjects",
                column: "CollegeId");

            migrationBuilder.AddForeignKey(
                name: "FK_subjects_Colleges_CollegeId",
                table: "subjects",
                column: "CollegeId",
                principalTable: "Colleges",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_subjects_Colleges_CollegeId",
                table: "subjects");

            migrationBuilder.DropIndex(
                name: "IX_subjects_CollegeId",
                table: "subjects");

            migrationBuilder.DropColumn(
                name: "CollegeId",
                table: "subjects");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrivateSchoolProject.Migrations
{
    /// <inheritdoc />
    public partial class AddClassToAssessment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClassID",
                table: "Assessments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_ClassID",
                table: "Assessments",
                column: "ClassID");

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_Classes_ClassID",
                table: "Assessments",
                column: "ClassID",
                principalTable: "Classes",
                principalColumn: "ClassID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_Classes_ClassID",
                table: "Assessments");

            migrationBuilder.DropIndex(
                name: "IX_Assessments_ClassID",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "ClassID",
                table: "Assessments");
        }
    }
}

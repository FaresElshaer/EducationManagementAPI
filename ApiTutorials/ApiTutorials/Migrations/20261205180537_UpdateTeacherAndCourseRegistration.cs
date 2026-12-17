
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationManagementAPIs.Migrations
{
    public partial class UpdateTeacherAndCourseRegistration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseRegistrations",
                table: "CourseRegistrations");

            // Remove the old non-identity column
            migrationBuilder.DropColumn(
                name: "CourseRegistrationId",
                table: "CourseRegistrations");

            // Recreate it as an Identity column
            migrationBuilder.AddColumn<int>(
                name: "CourseRegistrationId",
                table: "CourseRegistrations",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "TeacherId",
                table: "Courses",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseRegistrations",
                table: "CourseRegistrations",
                column: "CourseRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_TeacherId",
                table: "Courses",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseRegistrations_StudentId_CourseId",
                table: "CourseRegistrations",
                columns: new[] { "StudentId", "CourseId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Teachers_TeacherId",
                table: "Courses",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Teachers_TeacherId",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_Courses_TeacherId",
                table: "Courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseRegistrations",
                table: "CourseRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_CourseRegistrations_StudentId_CourseId",
                table: "CourseRegistrations");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "CourseRegistrationId",
                table: "CourseRegistrations");

            migrationBuilder.AddColumn<int>(
                name: "CourseRegistrationId",
                table: "CourseRegistrations",
                type: "int",
                nullable: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseRegistrations",
                table: "CourseRegistrations",
                columns: new[] { "StudentId", "CourseId" });
        }
    }
}

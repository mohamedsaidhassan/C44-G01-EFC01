using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFsession1.Migrations
{
    /// <inheritdoc />
    public partial class ITIdbRelations8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "department_id",
                table: "Instructors",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Ins_id",
                table: "Departments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "Courses_Instructors",
                columns: table => new
                {
                    inst_Id = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    evaluate = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses_Instructors", x => new { x.CourseID, x.inst_Id });
                    table.ForeignKey(
                        name: "FK_Courses_Instructors_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_Instructors_Instructors_inst_Id",
                        column: x => x.inst_Id,
                        principalTable: "Instructors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentCourses",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Grade = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentCourses", x => new { x.StudentId, x.CourseId });
                    table.ForeignKey(
                        name: "FK_StudentCourses_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentCourses_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_Dep_id",
                table: "Students",
                column: "Dep_id");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_department_id",
                table: "Instructors",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Ins_id",
                table: "Departments",
                column: "Ins_id",
                unique: true,
                filter: "[Ins_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_topic_id",
                table: "Courses",
                column: "topic_id");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_Instructors_inst_Id",
                table: "Courses_Instructors",
                column: "inst_Id");

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourses_CourseId",
                table: "StudentCourses",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Topics_topic_id",
                table: "Courses",
                column: "topic_id",
                principalTable: "Topics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Instructors_Ins_id",
                table: "Departments",
                column: "Ins_id",
                principalTable: "Instructors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_Departments_department_id",
                table: "Instructors",
                column: "department_id",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_Dep_id",
                table: "Students",
                column: "Dep_id",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Topics_topic_id",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Instructors_Ins_id",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_Departments_department_id",
                table: "Instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_Dep_id",
                table: "Students");

            migrationBuilder.DropTable(
                name: "Courses_Instructors");

            migrationBuilder.DropTable(
                name: "StudentCourses");

            migrationBuilder.DropIndex(
                name: "IX_Students_Dep_id",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Instructors_department_id",
                table: "Instructors");

            migrationBuilder.DropIndex(
                name: "IX_Departments_Ins_id",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Courses_topic_id",
                table: "Courses");

            migrationBuilder.AlterColumn<int>(
                name: "department_id",
                table: "Instructors",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Ins_id",
                table: "Departments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}

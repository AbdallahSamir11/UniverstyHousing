using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddingClassesConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Rooms_RoomId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "NewEgyptianStudent_HighSchoolDivision",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "NewEgyptianStudent_HighSchoolGPA",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "NewEgyptianStudent_HighSchoolPercentage",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "OldEgyptianStudent_HousingInPreviousYears",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "OldEgyptianStudent_RatingPercentage",
                table: "Students");

            migrationBuilder.AlterColumn<string>(
                name: "RatingOfTheLastYear",
                table: "Students",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NationalIdOrPassportNumber",
                table: "Students",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "HousingInPreviousYears",
                table: "Students",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HighSchoolDivision",
                table: "Students",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AcademicYear",
                table: "Students",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Buildings",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsOpened",
                table: "Phases",
                type: "bit",
                nullable: false,
                computedColumnSql: "CASE WHEN GETUTCDATE() >= CAST(StartDate AS DATETIME) AND GETUTCDATE() <= CAST(EndDate AS DATETIME) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END",
                stored: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.CreateIndex(
                name: "IX_Students_AcademicYear",
                table: "Students",
                column: "AcademicYear");

            migrationBuilder.CreateIndex(
                name: "IX_Students_NationalIdOrPassportNumber",
                table: "Students",
                column: "NationalIdOrPassportNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Buildings_Name",
                table: "Buildings",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Rooms_RoomId",
                table: "Students",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Rooms_RoomId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_AcademicYear",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_NationalIdOrPassportNumber",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Buildings_Name",
                table: "Buildings");

            migrationBuilder.AlterColumn<string>(
                name: "RatingOfTheLastYear",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NationalIdOrPassportNumber",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "HousingInPreviousYears",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HighSchoolDivision",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AcademicYear",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewEgyptianStudent_HighSchoolDivision",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "NewEgyptianStudent_HighSchoolGPA",
                table: "Students",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "NewEgyptianStudent_HighSchoolPercentage",
                table: "Students",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OldEgyptianStudent_HousingInPreviousYears",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "OldEgyptianStudent_RatingPercentage",
                table: "Students",
                type: "float",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsOpened",
                table: "Phases",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComputedColumnSql: "CASE WHEN GETUTCDATE() >= CAST(StartDate AS DATETIME) AND GETUTCDATE() <= CAST(EndDate AS DATETIME) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Rooms_RoomId",
                table: "Students",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id");
        }
    }
}

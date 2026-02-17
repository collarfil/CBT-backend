using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CBTWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddNewColumnsToTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAutoScored",
                table: "Responses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "ScoreAwarded",
                table: "Responses",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedImagePath",
                table: "Responses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkingSteps",
                table: "Responses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExpectedAnswer",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxScore",
                table: "Questions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ScoringRubric",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAutoScored",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "ScoreAwarded",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "UploadedImagePath",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "WorkingSteps",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "ExpectedAnswer",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "MaxScore",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "ScoringRubric",
                table: "Questions");
        }
    }
}

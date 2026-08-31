using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FIMP.API.Migrations
{
    /// <inheritdoc />
    public partial class AddFileUrlsToAssessmentAndPublication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PdfUrl",
                table: "Publications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SheetUrl",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PdfUrl",
                table: "Publications");

            migrationBuilder.DropColumn(
                name: "SheetUrl",
                table: "Assessments");
        }
    }
}

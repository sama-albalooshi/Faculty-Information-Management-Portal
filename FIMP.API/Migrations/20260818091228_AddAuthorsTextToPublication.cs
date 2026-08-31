using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FIMP.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthorsTextToPublication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Authors",
                table: "Publications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Authors",
                table: "Publications");
        }
    }
}

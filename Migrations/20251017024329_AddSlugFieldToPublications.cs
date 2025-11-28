using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PumaGram.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSlugFieldToPublications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Publications",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Publications");
        }
    }
}

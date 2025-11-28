using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PumaGram.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationPublicationsAndVisibilities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Publications_VisibilityId",
                table: "Publications",
                column: "VisibilityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Publications_Visibilitys_VisibilityId",
                table: "Publications",
                column: "VisibilityId",
                principalTable: "Visibilitys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Publications_Visibilitys_VisibilityId",
                table: "Publications");

            migrationBuilder.DropIndex(
                name: "IX_Publications_VisibilityId",
                table: "Publications");
        }
    }
}

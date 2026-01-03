using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Biris_Tudor_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class Author : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Authors_Book_BookID",
                table: "Authors");

            migrationBuilder.DropIndex(
                name: "IX_Authors_BookID",
                table: "Authors");

            migrationBuilder.DropColumn(
                name: "BookID",
                table: "Authors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BookID",
                table: "Authors",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Authors_BookID",
                table: "Authors",
                column: "BookID");

            migrationBuilder.AddForeignKey(
                name: "FK_Authors_Book_BookID",
                table: "Authors",
                column: "BookID",
                principalTable: "Book",
                principalColumn: "ID");
        }
    }
}

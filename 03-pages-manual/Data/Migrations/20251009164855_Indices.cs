using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _03_pages_manual.Data.Migrations
{
    /// <inheritdoc />
    public partial class Indices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "idx_NC",
                table: "Alumnos",
                column: "NC",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_NC",
                table: "Alumnos");
        }
    }
}

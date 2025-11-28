using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _03_pages_manual.Data.Migrations
{
    /// <inheritdoc />
    public partial class Propietario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerID",
                table: "Alumnos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerID",
                table: "Alumnos");
        }
    }
}

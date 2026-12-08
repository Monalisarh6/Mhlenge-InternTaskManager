using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternTaskManager.Migrations
{
    /// <inheritdoc />
    public partial class FixPublicHolidayName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nmae",
                table: "PublicHolidays",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "PublicHolidays",
                newName: "Nmae");
        }
    }
}

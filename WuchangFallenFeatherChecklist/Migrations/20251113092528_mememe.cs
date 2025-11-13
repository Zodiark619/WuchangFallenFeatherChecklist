using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WuchangFallenFeatherChecklist.Migrations
{
    /// <inheritdoc />
    public partial class mememe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "Checklists");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "Checklists",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}

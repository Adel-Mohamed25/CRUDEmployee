using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRUDEmployee.Migrations
{
    /// <inheritdoc />
    public partial class addCapacityColumToDepartmentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Departments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Departments");
        }
    }
}

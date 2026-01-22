using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SklepInterrnetowy.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNameToOrderItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProductName",
                table: "OrderItems",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "OrderItems",
                newName: "ProductName");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeShopApi.Migrations
{
    /// <inheritdoc />
    public partial class SupplierRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Available",
                table: "Product",
                newName: "IsAvailable");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyName",
                table: "Supplier",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "phone",
                table: "Supplier",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_CompanyName",
                table: "Supplier",
                column: "CompanyName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Supplier_CompanyName",
                table: "Supplier");

            migrationBuilder.DropColumn(
                name: "phone",
                table: "Supplier");

            migrationBuilder.RenameColumn(
                name: "IsAvailable",
                table: "Product",
                newName: "Available");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyName",
                table: "Supplier",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}

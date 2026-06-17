using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClothShopManagement_API.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderNewFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AcceptTerms",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CustomerImagePath",
                table: "Orders",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptTerms",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CustomerImagePath",
                table: "Orders");
        }
    }
}

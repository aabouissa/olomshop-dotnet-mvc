using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OlomShop.Migrations;

/// <inheritdoc />
public partial class _20261211172747_AddProductOwner : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "OwnerId",
            table: "Products",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "OwnerId",
            table: "Products");
    }
}

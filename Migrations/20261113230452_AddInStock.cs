using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OlomShop.Migrations;

/// <inheritdoc />
public partial class _20261113230452_AddInStock : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "InStock",
            table: "Products",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "InStock",
            table: "Products");
    }
}

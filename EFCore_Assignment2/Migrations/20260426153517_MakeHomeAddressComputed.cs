using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore_Assignment2.Migrations
{
    /// <inheritdoc />
    public partial class MakeHomeAddressComputed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "HomeAddress",
                table: "Attendees",
                type: "nvarchar(max)",
                nullable: false,
                computedColumnSql: "[Street] + ', ' + [City] + ', ' + [Country] + ' ' + [PostalCode]",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "HomeAddress",
                table: "Attendees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldComputedColumnSql: "[Street] + ', ' + [City] + ', ' + [Country] + ' ' + [PostalCode]");
        }
    }
}

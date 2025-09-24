using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HunLottery.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWinningNumbersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the old covering_number column
            migrationBuilder.DropColumn(
                name: "covering_number",
                table: "winning_numbers");

            // Add the new matching_number column
            migrationBuilder.AddColumn<int>(
                name: "matching_number",
                table: "winning_numbers",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Add back the covering_number column
            migrationBuilder.AddColumn<string>(
                name: "covering_number",
                table: "winning_numbers",
                type: "text",
                nullable: false,
                defaultValue: "");

            // Drop the matching_number column
            migrationBuilder.DropColumn(
                name: "matching_number",
                table: "winning_numbers");
        }
    }
}

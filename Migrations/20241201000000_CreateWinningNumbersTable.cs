using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HunLottery.Migrations
{
    /// <inheritdoc />
    public partial class CreateWinningNumbersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "winning_numbers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sequence_number = table.Column<int>(type: "integer", nullable: false),
                    draw_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    winning_numbers = table.Column<string>(type: "text", nullable: false),
                    covering_number = table.Column<string>(type: "text", nullable: false),
                    match_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_winning_numbers", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_winning_numbers_sequence_number",
                table: "winning_numbers",
                column: "sequence_number");

            migrationBuilder.CreateIndex(
                name: "IX_winning_numbers_draw_date",
                table: "winning_numbers",
                column: "draw_date");

            migrationBuilder.CreateIndex(
                name: "IX_winning_numbers_match_count",
                table: "winning_numbers",
                column: "match_count");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "winning_numbers");
        }
    }
}

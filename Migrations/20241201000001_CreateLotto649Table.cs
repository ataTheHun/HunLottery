using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HunLottery.Migrations
{
    /// <inheritdoc />
    public partial class CreateLotto649Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Table already exists, just ensure it's in migration history
            // No need to create the table as it already exists
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Table already exists, no need to drop it
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreatBankApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Baseline: existing database tables are already present.
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Intentionally empty to protect existing database tables.
        }
    }
}

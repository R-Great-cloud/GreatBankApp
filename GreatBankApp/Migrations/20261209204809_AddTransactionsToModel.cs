using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreatBankApp.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionsToModel : Migration
    {
        /// <inheritdoc />
       protected override void Up(MigrationBuilder migrationBuilder)
{
    // Transactions table already exists.
    // Its schema is already configured in the database.
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    // Intentionally empty to preserve existing transaction records.
}
    }
}

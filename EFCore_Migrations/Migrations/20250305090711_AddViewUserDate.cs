using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore_Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddViewUserDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(File.ReadAllText("Database/Create_ViewUserData.sql"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(File.ReadAllText("Database/Drop_ViewUserData.sql"));
        }
    }
}

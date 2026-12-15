using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAppAgroAPI.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyUserStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Users SET UserStatus = 'Approved' WHERE UserStatus <> 'Suspended' ");
            migrationBuilder.Sql("UPDATE Users SET IsActive = 1 WHERE IsActive = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

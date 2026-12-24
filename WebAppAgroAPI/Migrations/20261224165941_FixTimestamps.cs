using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAppAgroAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Parcels SET InsertedAt = GETUTCDATE(), ModifiedAt = GETUTCDATE() WHERE InsertedAt = '0001-01-01'");
            migrationBuilder.Sql("UPDATE SubsidyApplications SET InsertedAt = GETUTCDATE(), ModifiedAt = GETUTCDATE() WHERE InsertedAt = '0001-01-01'");
            migrationBuilder.Sql("UPDATE ApplicationParcels SET InsertedAt = GETUTCDATE(), ModifiedAt = GETUTCDATE() WHERE InsertedAt = '0001-01-01'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }

        
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BloodDonationApp.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Notifications_DonorId",
                table: "Notifications");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_DonorId_IsRead",
                table: "Notifications",
                columns: new[] { "DonorId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_Donors_BloodType_City_State_IsAvailable",
                table: "Donors",
                columns: new[] { "BloodType", "City", "State", "IsAvailable" });

            migrationBuilder.CreateIndex(
                name: "IX_BloodRequests_Status_BloodType_CreatedAt",
                table: "BloodRequests",
                columns: new[] { "Status", "BloodType", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                column: "Timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Notifications_DonorId_IsRead",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Donors_BloodType_City_State_IsAvailable",
                table: "Donors");

            migrationBuilder.DropIndex(
                name: "IX_BloodRequests_Status_BloodType_CreatedAt",
                table: "BloodRequests");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_DonorId",
                table: "Notifications",
                column: "DonorId");
        }
    }
}

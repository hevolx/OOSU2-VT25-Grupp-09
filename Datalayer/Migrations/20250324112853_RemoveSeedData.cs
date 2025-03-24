using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datalayer.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EquipmentLoans",
                keyColumn: "EquipmentLoanId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Participations",
                keyColumn: "ParticipationId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "MemberId",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MemberId", "DateOfBirth", "Email", "FirstName", "LastName", "Password", "PaymentStatus", "PhoneNumber", "Points", "UserName", "UserPicture", "Weight" },
                values: new object[] { 1, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "alice@example.com", "Alice", "Johnson", "password123", true, "1234567890", 0, "alicej", "https://randomuser.me/api/portraits/women/40.jpg", 70.5 });

            migrationBuilder.InsertData(
                table: "EquipmentLoans",
                columns: new[] { "EquipmentLoanId", "EndTime", "EquipmentId", "MemberId", "StartTime" },
                values: new object[] { 1, new DateTime(2023, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, new DateTime(2023, 10, 1, 9, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Participations",
                columns: new[] { "ParticipationId", "HasAttended", "MemberId", "TrainingSessionId" },
                values: new object[] { 1, false, 1, 1 });
        }
    }
}

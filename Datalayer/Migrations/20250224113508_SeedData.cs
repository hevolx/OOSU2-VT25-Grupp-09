using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datalayer.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Coaches",
                columns: new[] { "CoachId", "FirstName", "LastName", "Password", "Specialization", "UserName" },
                values: new object[] { 1, "John", "Doe", "test", "Fitness", "johndoe" });

            migrationBuilder.InsertData(
                table: "Equipments",
                columns: new[] { "EquipmentId", "Category", "EquipmentCondition", "EquipmentName", "Quantity" },
                values: new object[] { 1, "Cardio", "Ny", "Treadmill", 5 });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MemberId", "DateOfBirth", "Email", "FirstName", "LastName", "Password", "PaymentStatus", "PhoneNumber", "UserName" },
                values: new object[] { 1, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "alice@example.com", "Alice", "Johnson", "password123", true, "1234567890", "alicej" });

            migrationBuilder.InsertData(
                table: "EquipmentLoans",
                columns: new[] { "EquipmentLoanId", "EndTime", "EquipmentId", "MemberId", "StartTime" },
                values: new object[] { 1, new DateTime(2023, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, new DateTime(2023, 10, 1, 9, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "TrainingSessions",
                columns: new[] { "TrainingSessionId", "ActivityName", "CoachId", "Location", "StartDate", "StartTime" },
                values: new object[] { 1, "Morning Yoga", 1, "Room A", new DateOnly(2023, 10, 1), new TimeOnly(6, 0, 0) });

            migrationBuilder.InsertData(
                table: "Participations",
                columns: new[] { "ParticipationId", "MemberId", "TrainingSessionId" },
                values: new object[] { 1, 1, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                table: "Equipments",
                keyColumn: "EquipmentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "MemberId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "TrainingSessionId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Coaches",
                keyColumn: "CoachId",
                keyValue: 1);
        }
    }
}

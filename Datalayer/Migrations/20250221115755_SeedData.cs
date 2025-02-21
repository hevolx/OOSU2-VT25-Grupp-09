using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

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
                values: new object[] { 1, "Sam", "Airey", "password", "Fotbollstränare", "Sam333" });

            migrationBuilder.InsertData(
                table: "Equipments",
                columns: new[] { "EquipmentID", "Category", "EquipmentCondition", "EquipmentName", "Quantity" },
                values: new object[,]
                {
                    { 1, "Boll", "Ny", "Fotboll", 3 },
                    { 2, "Boll", "Ny", "Tennisboll", 2 }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MemberId", "DateOfBirth", "Email", "FirstName", "LastName", "Password", "PaymentStatus", "PhoneNumber", "UserName" },
                values: new object[] { 1, new DateTime(2003, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "dslr@gmail.com", "Love", "Holmgren", "password", true, "0723123452", "hevol" });

            migrationBuilder.InsertData(
                table: "TrainingSessions",
                columns: new[] { "TrainingSessionId", "ActivityName", "Location", "StartDate" },
                values: new object[] { 1, "Fotboll", "Göteborg", new DateTime(2024, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Coaches",
                keyColumn: "CoachId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "EquipmentID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "EquipmentID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "MemberId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "TrainingSessionId",
                keyValue: 1);
        }
    }
}

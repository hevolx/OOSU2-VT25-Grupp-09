using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datalayer.Migrations
{
    /// <inheritdoc />
    public partial class _12331 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentLoan_Equipments_EquipmentId",
                table: "EquipmentLoan");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentLoan_Members_MemberId",
                table: "EquipmentLoan");

            migrationBuilder.DropForeignKey(
                name: "FK_Participation_Members_MemberId",
                table: "Participation");

            migrationBuilder.DropForeignKey(
                name: "FK_Participation_TrainingSessions_TrainingSessionId",
                table: "Participation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Participation",
                table: "Participation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EquipmentLoan",
                table: "EquipmentLoan");

            migrationBuilder.DeleteData(
                table: "Coaches",
                keyColumn: "CoachId",
                keyValue: 1);

            migrationBuilder.RenameTable(
                name: "Participation",
                newName: "Participations");

            migrationBuilder.RenameTable(
                name: "EquipmentLoan",
                newName: "EquipmentLoans");

            migrationBuilder.RenameIndex(
                name: "IX_Participation_TrainingSessionId",
                table: "Participations",
                newName: "IX_Participations_TrainingSessionId");

            migrationBuilder.RenameIndex(
                name: "IX_Participation_MemberId",
                table: "Participations",
                newName: "IX_Participations_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_EquipmentLoan_MemberId",
                table: "EquipmentLoans",
                newName: "IX_EquipmentLoans_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_EquipmentLoan_EquipmentId",
                table: "EquipmentLoans",
                newName: "IX_EquipmentLoans_EquipmentId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "Members",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Participations",
                table: "Participations",
                column: "ParticipationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EquipmentLoans",
                table: "EquipmentLoans",
                column: "EquipmentLoanId");

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentLoans_Equipments_EquipmentId",
                table: "EquipmentLoans",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentLoans_Members_MemberId",
                table: "EquipmentLoans",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Participations_Members_MemberId",
                table: "Participations",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Participations_TrainingSessions_TrainingSessionId",
                table: "Participations",
                column: "TrainingSessionId",
                principalTable: "TrainingSessions",
                principalColumn: "TrainingSessionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentLoans_Equipments_EquipmentId",
                table: "EquipmentLoans");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentLoans_Members_MemberId",
                table: "EquipmentLoans");

            migrationBuilder.DropForeignKey(
                name: "FK_Participations_Members_MemberId",
                table: "Participations");

            migrationBuilder.DropForeignKey(
                name: "FK_Participations_TrainingSessions_TrainingSessionId",
                table: "Participations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Participations",
                table: "Participations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EquipmentLoans",
                table: "EquipmentLoans");

            migrationBuilder.RenameTable(
                name: "Participations",
                newName: "Participation");

            migrationBuilder.RenameTable(
                name: "EquipmentLoans",
                newName: "EquipmentLoan");

            migrationBuilder.RenameIndex(
                name: "IX_Participations_TrainingSessionId",
                table: "Participation",
                newName: "IX_Participation_TrainingSessionId");

            migrationBuilder.RenameIndex(
                name: "IX_Participations_MemberId",
                table: "Participation",
                newName: "IX_Participation_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_EquipmentLoans_MemberId",
                table: "EquipmentLoan",
                newName: "IX_EquipmentLoan_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_EquipmentLoans_EquipmentId",
                table: "EquipmentLoan",
                newName: "IX_EquipmentLoan_EquipmentId");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DateOfBirth",
                table: "Members",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Participation",
                table: "Participation",
                column: "ParticipationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EquipmentLoan",
                table: "EquipmentLoan",
                column: "EquipmentLoanId");

            migrationBuilder.InsertData(
                table: "Coaches",
                columns: new[] { "CoachId", "FirstName", "LastName", "Password", "Specialization", "UserName" },
                values: new object[] { 1, "Admin", "Coach", "TestPassword1", "Fotboll", "Testuser1" });

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentLoan_Equipments_EquipmentId",
                table: "EquipmentLoan",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentLoan_Members_MemberId",
                table: "EquipmentLoan",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Participation_Members_MemberId",
                table: "Participation",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Participation_TrainingSessions_TrainingSessionId",
                table: "Participation",
                column: "TrainingSessionId",
                principalTable: "TrainingSessions",
                principalColumn: "TrainingSessionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

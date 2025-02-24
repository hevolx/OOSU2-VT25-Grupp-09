using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datalayer.Migrations
{
    /// <inheritdoc />
    public partial class UppdateradTrainingSessionAttribut : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Participation_TrainingSession_TrainingSessionId",
                table: "Participation");

            migrationBuilder.DropForeignKey(
                name: "FK_Session_TrainingSession_TrainingSessionId",
                table: "Session");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrainingSession",
                table: "TrainingSession");

            migrationBuilder.RenameTable(
                name: "TrainingSession",
                newName: "TrainingSessions");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "TrainingSessions",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "StartTime",
                table: "TrainingSessions",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrainingSessions",
                table: "TrainingSessions",
                column: "TrainingSessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Participation_TrainingSessions_TrainingSessionId",
                table: "Participation",
                column: "TrainingSessionId",
                principalTable: "TrainingSessions",
                principalColumn: "TrainingSessionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Session_TrainingSessions_TrainingSessionId",
                table: "Session",
                column: "TrainingSessionId",
                principalTable: "TrainingSessions",
                principalColumn: "TrainingSessionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Participation_TrainingSessions_TrainingSessionId",
                table: "Participation");

            migrationBuilder.DropForeignKey(
                name: "FK_Session_TrainingSessions_TrainingSessionId",
                table: "Session");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrainingSessions",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "TrainingSessions");

            migrationBuilder.RenameTable(
                name: "TrainingSessions",
                newName: "TrainingSession");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                table: "TrainingSession",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrainingSession",
                table: "TrainingSession",
                column: "TrainingSessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Participation_TrainingSession_TrainingSessionId",
                table: "Participation",
                column: "TrainingSessionId",
                principalTable: "TrainingSession",
                principalColumn: "TrainingSessionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Session_TrainingSession_TrainingSessionId",
                table: "Session",
                column: "TrainingSessionId",
                principalTable: "TrainingSession",
                principalColumn: "TrainingSessionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

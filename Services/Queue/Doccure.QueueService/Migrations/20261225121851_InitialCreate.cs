using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doccure.QueueService.Migrations;

/// <inheritdoc />
public partial class _20261225121851_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PatientQueues",
            columns: table => new
            {
                PatientQueueId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PatientName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PatientId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                BranchId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                QueueNumber = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                BranchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AppointmentTime = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PatientQueues", x => x.PatientQueueId);
            });

        migrationBuilder.CreateTable(
            name: "ScheduledAppointments",
            columns: table => new
            {
                AppointmentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DoctorId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                BranchId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                PatientId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                ReceivedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastEventOccurredOnUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                NotificationSentAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastNotifiedEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                NotificationLockToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                NotificationLockedUntilUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScheduledAppointments", x => x.AppointmentId);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ScheduledAppointments_EventId",
            table: "ScheduledAppointments",
            column: "EventId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ScheduledAppointments_NotificationLockedUntilUtc",
            table: "ScheduledAppointments",
            column: "NotificationLockedUntilUtc");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PatientQueues");

        migrationBuilder.DropTable(
            name: "ScheduledAppointments");
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doccure.PrescriptionService.Migrations;

/// <inheritdoc />
public partial class _20261225121846_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Prescriptions",
            columns: table => new
            {
                PrescriptionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AppointmentId = table.Column<int>(type: "int", nullable: false),
                DoctorId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PatientId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Prescriptions", x => x.PrescriptionId);
            });

        migrationBuilder.CreateTable(
            name: "PrescriptionItems",
            columns: table => new
            {
                PrescriptionItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MedicineName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Usage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Duration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PrescriptionId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrescriptionItems", x => x.PrescriptionItemId);
                table.ForeignKey(
                    name: "FK_PrescriptionItems_Prescriptions_PrescriptionId",
                    column: x => x.PrescriptionId,
                    principalTable: "Prescriptions",
                    principalColumn: "PrescriptionId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PrescriptionItems_PrescriptionId",
            table: "PrescriptionItems",
            column: "PrescriptionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PrescriptionItems");

        migrationBuilder.DropTable(
            name: "Prescriptions");
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Doccure.SearchService.Migrations;

/// <inheritdoc />
public partial class _20261225121856_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Doctors",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Speciality = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                BranchName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Rating = table.Column<double>(type: "float", nullable: false),
                ExperienceYear = table.Column<int>(type: "int", nullable: false),
                IsAvailable = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Doctors", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Doctors");
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sfa.Api.Migrations;

/// <inheritdoc />
public partial class _20261222065544_CreateLeeds : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Leads",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Company = table.Column<string>(type: "TEXT", nullable: false),
                ContactName = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: true),
                Value = table.Column<double>(type: "REAL", nullable: false),
                Stage = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Leads", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Leads");
    }
}

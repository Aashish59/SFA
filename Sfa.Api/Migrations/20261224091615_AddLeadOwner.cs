using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sfa.Api.Migrations;

/// <inheritdoc />
public partial class _20261224091615_AddLeadOwner : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "OwnerId",
            table: "Leads",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Leads_OwnerId",
            table: "Leads",
            column: "OwnerId");

        migrationBuilder.AddForeignKey(
            name: "FK_Leads_Users_OwnerId",
            table: "Leads",
            column: "OwnerId",
            principalTable: "Users",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Leads_Users_OwnerId",
            table: "Leads");

        migrationBuilder.DropIndex(
            name: "IX_Leads_OwnerId",
            table: "Leads");

        migrationBuilder.DropColumn(
            name: "OwnerId",
            table: "Leads");
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sfa.Api.Migrations;

/// <inheritdoc />
public partial class _20261225074400_AddLeadNotes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "TerritoryId",
            table: "Users",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "TerritoryId",
            table: "Leads",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "LeadNotes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                LeadId = table.Column<int>(type: "INTEGER", nullable: false),
                UserId = table.Column<int>(type: "INTEGER", nullable: false),
                Text = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LeadNotes", x => x.Id);
                table.ForeignKey(
                    name: "FK_LeadNotes_Leads_LeadId",
                    column: x => x.LeadId,
                    principalTable: "Leads",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_LeadNotes_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Territories",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Territories", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Users_TerritoryId",
            table: "Users",
            column: "TerritoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Leads_TerritoryId",
            table: "Leads",
            column: "TerritoryId");

        migrationBuilder.CreateIndex(
            name: "IX_LeadNotes_LeadId",
            table: "LeadNotes",
            column: "LeadId");

        migrationBuilder.CreateIndex(
            name: "IX_LeadNotes_UserId",
            table: "LeadNotes",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Territories_Name",
            table: "Territories",
            column: "Name",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Leads_Territories_TerritoryId",
            table: "Leads",
            column: "TerritoryId",
            principalTable: "Territories",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Users_Territories_TerritoryId",
            table: "Users",
            column: "TerritoryId",
            principalTable: "Territories",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Leads_Territories_TerritoryId",
            table: "Leads");

        migrationBuilder.DropForeignKey(
            name: "FK_Users_Territories_TerritoryId",
            table: "Users");

        migrationBuilder.DropTable(
            name: "LeadNotes");

        migrationBuilder.DropTable(
            name: "Territories");

        migrationBuilder.DropIndex(
            name: "IX_Users_TerritoryId",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Leads_TerritoryId",
            table: "Leads");

        migrationBuilder.DropColumn(
            name: "TerritoryId",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "TerritoryId",
            table: "Leads");
    }
}

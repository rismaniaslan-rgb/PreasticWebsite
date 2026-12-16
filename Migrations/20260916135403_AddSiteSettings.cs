using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PreasticWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddSiteSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PLAPrice = table.Column<int>(type: "INTEGER", nullable: false),
                    PLASetupFee = table.Column<int>(type: "INTEGER", nullable: false),
                    ABSPrice = table.Column<int>(type: "INTEGER", nullable: false),
                    ABSSetupFee = table.Column<int>(type: "INTEGER", nullable: false),
                    PETGPrice = table.Column<int>(type: "INTEGER", nullable: false),
                    PETGSetupFee = table.Column<int>(type: "INTEGER", nullable: false),
                    NylonPrice = table.Column<int>(type: "INTEGER", nullable: false),
                    NylonSetupFee = table.Column<int>(type: "INTEGER", nullable: false),
                    HourlyRate = table.Column<int>(type: "INTEGER", nullable: false),
                    FilamentMarkup = table.Column<int>(type: "INTEGER", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SiteSettings",
                columns: new[] { "Id", "ABSPrice", "ABSSetupFee", "FilamentMarkup", "HourlyRate", "LastUpdated", "NylonPrice", "NylonSetupFee", "PETGPrice", "PETGSetupFee", "PLAPrice", "PLASetupFee" },
                values: new object[] { 1, 1650000, 100000, 20, 50000, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2500000, 120000, 1800000, 100000, 1200000, 80000 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiteSettings");
        }
    }
}

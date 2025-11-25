using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstrumentService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "TestResultRaws",
                schema: "public",
                columns: table => new
                {
                    TestResultRawId = table.Column<Guid>(type: "uuid", nullable: false),
                    TestResultId = table.Column<Guid>(type: "uuid", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestResultRaws", x => x.TestResultRawId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestResultRaws_TestResultId_CreatedBy",
                schema: "public",
                table: "TestResultRaws",
                columns: new[] { "TestResultId", "CreatedBy" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestResultRaws",
                schema: "public");
        }
    }
}

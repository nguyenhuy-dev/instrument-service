using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstrumentService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldTestOrderIdIntoTestResultRaw : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TestResultRaws_TestResultId_CreatedBy",
                schema: "public",
                table: "TestResultRaws");

            migrationBuilder.AddColumn<Guid>(
                name: "TestOrderId",
                schema: "public",
                table: "TestResultRaws",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TestResultRaws_TestResultId_TestOrderId_CreatedBy",
                schema: "public",
                table: "TestResultRaws",
                columns: new[] { "TestResultId", "TestOrderId", "CreatedBy" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TestResultRaws_TestResultId_TestOrderId_CreatedBy",
                schema: "public",
                table: "TestResultRaws");

            migrationBuilder.DropColumn(
                name: "TestOrderId",
                schema: "public",
                table: "TestResultRaws");

            migrationBuilder.CreateIndex(
                name: "IX_TestResultRaws_TestResultId_CreatedBy",
                schema: "public",
                table: "TestResultRaws",
                columns: new[] { "TestResultId", "CreatedBy" });
        }
    }
}

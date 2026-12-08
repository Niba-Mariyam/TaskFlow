using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedSampleProjectcs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "ProjectId", "CreatedAt", "Description", "ModifiedAt", "ProjectName" },
                values: new object[] { 9999, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Inserted by a migration", null, "Sample Project(seeded)" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 9999);
        }
    }
}

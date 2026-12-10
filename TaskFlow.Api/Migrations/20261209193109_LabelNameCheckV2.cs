using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class LabelNameCheckV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Labels_Name_NotEmpty",
                table: "Labels");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Labels_Name_NotEmpty",
                table: "Labels",
                sql: "[Name] <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Labels_Name_NotEmpty",
                table: "Labels");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Labels_Name_NotEmpty",
                table: "Labels",
                sql: "LEN([Name]) > 0");
        }
    }
}

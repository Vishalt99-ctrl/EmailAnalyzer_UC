using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarkantEmailAnalyzer.API.Migrations
{
    /// <inheritdoc />
    public partial class AddGraphMessageId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GraphMessageId",
                table: "EmailCases",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GraphMessageId",
                table: "EmailCases");
        }
    }
}

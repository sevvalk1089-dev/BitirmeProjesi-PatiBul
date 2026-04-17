using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatiBul.Data.Migrations
{
    /// <inheritdoc />
    public partial class DogUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LitterSize",
                table: "Dogs",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LitterSize",
                table: "Dogs");
        }
    }
}

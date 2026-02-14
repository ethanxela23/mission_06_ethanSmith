using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mission06_Smith_Ethan.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LentTo",
                table: "Movies");

            migrationBuilder.AddColumn<bool>(
                name: "Lent",
                table: "Movies",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Lent",
                table: "Movies");

            migrationBuilder.AddColumn<string>(
                name: "LentTo",
                table: "Movies",
                type: "TEXT",
                nullable: true);
        }
    }
}

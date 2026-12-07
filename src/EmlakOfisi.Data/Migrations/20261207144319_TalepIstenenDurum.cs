using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmlakOfisi.Data.Migrations
{
    /// <inheritdoc />
    public partial class TalepIstenenDurum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IstenenDurum",
                table: "Talepler",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IstenenDurum",
                table: "Talepler");
        }
    }
}

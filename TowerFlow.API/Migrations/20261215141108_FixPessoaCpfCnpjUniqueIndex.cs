using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TowerFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class FixPessoaCpfCnpjUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pessoas_IdCondominio",
                table: "Pessoas");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Pessoas_IdCondominio",
                table: "Pessoas",
                column: "IdCondominio");
        }
    }
}
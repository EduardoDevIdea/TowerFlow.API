using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TowerFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPessoaEmailUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Pessoas_IdCondominio_Email",
                table: "Pessoas",
                columns: new[] { "IdCondominio", "Email" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pessoas_IdCondominio_Email",
                table: "Pessoas");
        }
    }
}

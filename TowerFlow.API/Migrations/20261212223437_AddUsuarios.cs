using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TowerFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdCondominio = table.Column<int>(type: "int", nullable: true),
                    Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Sobrenome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CpfCnpj = table.Column<string>(type: "varchar(18)", maxLength: 18, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SenhaHash = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Papel = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Usuarios_Condominios_IdCondominio",
                        column: x => x.IdCondominio,
                        principalTable: "Condominios",
                        principalColumn: "IdCondominio",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "IdUsuario", "Ativo", "CpfCnpj", "Email", "IdCondominio", "Nome", "Papel", "SenhaHash", "Sobrenome" },
                values: new object[,]
                {
                    { 1, true, "00.000.000/0001-00", "suporte@x.com", null, "Suporte", "suporte", "$2a$11$0AKVpkUDPzZpYDKjS0PACuV6LVK6J2pgqPAff0q9zXqobB37QMu1e", "X" },
                    { 2, true, "11.111.111/0001-11", "administrador@x.com", 1, "Admin", "administrador", "$2a$11$SJVuTrsZDn1X6a0iN8uOYet/j1R5RUDJ6t1Kd1X0Ev7U9h3seLa7W", "X" },
                    { 3, true, "22.222.222/0001-22", "portaria@x.com", 1, "Portaria", "portaria", "$2a$11$9HsZDP9IMz4J49z8eXQIEu0Ll0g1y1eBiFiLovZY5P78/3ufWqSQy", "X" },
                    { 4, true, "33.333.333/0001-33", "administrador@y.com", 2, "Admin", "administrador", "$2a$11$SJVuTrsZDn1X6a0iN8uOYet/j1R5RUDJ6t1Kd1X0Ev7U9h3seLa7W", "Y" },
                    { 5, true, "44.444.444/0001-44", "portaria@y.com", 2, "Portaria", "portaria", "$2a$11$9HsZDP9IMz4J49z8eXQIEu0Ll0g1y1eBiFiLovZY5P78/3ufWqSQy", "Y" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_CpfCnpj",
                table: "Usuarios",
                column: "CpfCnpj",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdCondominio",
                table: "Usuarios",
                column: "IdCondominio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}

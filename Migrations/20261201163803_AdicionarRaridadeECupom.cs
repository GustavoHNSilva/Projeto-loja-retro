using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojaRetro.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarRaridadeECupom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Raridade",
                table: "Produtos",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                // Produtos que já existiam passam a ser "Comum" (o padrão do model).
                defaultValue: "Comum");

            migrationBuilder.AddColumn<string>(
                name: "Cupom",
                table: "Pedidos",
                type: "TEXT",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Desconto",
                table: "Pedidos",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Raridade",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "Cupom",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "Desconto",
                table: "Pedidos");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaTarefas.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjusteNomeColunas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DataLeitura",
                table: "Tarefa",
                newName: "DataAlteracao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DataAlteracao",
                table: "Tarefa",
                newName: "DataLeitura");
        }
    }
}

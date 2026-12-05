using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgenciaTurismoParte1.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjustaRelacionamentos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DestinoPacoteTuristico_Destino_DestinosId",
                table: "DestinoPacoteTuristico");

            migrationBuilder.DropForeignKey(
                name: "FK_DestinoPacoteTuristico_PacotesTuristicos_PacoteTuristicoId",
                table: "DestinoPacoteTuristico");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Destino",
                table: "Destino");

            migrationBuilder.RenameTable(
                name: "Destino",
                newName: "Destinos");

            migrationBuilder.RenameColumn(
                name: "PacoteTuristicoId",
                table: "DestinoPacoteTuristico",
                newName: "PacotesId");

            migrationBuilder.RenameIndex(
                name: "IX_DestinoPacoteTuristico_PacoteTuristicoId",
                table: "DestinoPacoteTuristico",
                newName: "IX_DestinoPacoteTuristico_PacotesId");

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                table: "PacotesTuristicos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Clientes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Clientes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Pais",
                table: "Destinos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Destinos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Destinos",
                table: "Destinos",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DestinoPacoteTuristico_Destinos_DestinosId",
                table: "DestinoPacoteTuristico",
                column: "DestinosId",
                principalTable: "Destinos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DestinoPacoteTuristico_PacotesTuristicos_PacotesId",
                table: "DestinoPacoteTuristico",
                column: "PacotesId",
                principalTable: "PacotesTuristicos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DestinoPacoteTuristico_Destinos_DestinosId",
                table: "DestinoPacoteTuristico");

            migrationBuilder.DropForeignKey(
                name: "FK_DestinoPacoteTuristico_PacotesTuristicos_PacotesId",
                table: "DestinoPacoteTuristico");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Destinos",
                table: "Destinos");

            migrationBuilder.RenameTable(
                name: "Destinos",
                newName: "Destino");

            migrationBuilder.RenameColumn(
                name: "PacotesId",
                table: "DestinoPacoteTuristico",
                newName: "PacoteTuristicoId");

            migrationBuilder.RenameIndex(
                name: "IX_DestinoPacoteTuristico_PacotesId",
                table: "DestinoPacoteTuristico",
                newName: "IX_DestinoPacoteTuristico_PacoteTuristicoId");

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                table: "PacotesTuristicos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Pais",
                table: "Destino",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Destino",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Destino",
                table: "Destino",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DestinoPacoteTuristico_Destino_DestinosId",
                table: "DestinoPacoteTuristico",
                column: "DestinosId",
                principalTable: "Destino",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DestinoPacoteTuristico_PacotesTuristicos_PacoteTuristicoId",
                table: "DestinoPacoteTuristico",
                column: "PacoteTuristicoId",
                principalTable: "PacotesTuristicos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

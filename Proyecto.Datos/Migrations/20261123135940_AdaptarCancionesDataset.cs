using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto.Datos.Migrations
{
    /// <inheritdoc />
    public partial class AdaptarCancionesDataset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Acustica",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Bailabilidad",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Directo",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "DuracionMs",
                table: "Canciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Energia",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<bool>(
                name: "Explicita",
                table: "Canciones",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Genero",
                table: "Canciones",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<double>(
                name: "Habla",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Instrumentalidad",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "Modo",
                table: "Canciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Popularidad",
                table: "Canciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Tempo",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "Tonalidad",
                table: "Canciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Valencia",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "VolumenDb",
                table: "Canciones",
                type: "double",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Acustica",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Bailabilidad",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Directo",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "DuracionMs",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Energia",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Explicita",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Genero",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Habla",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Instrumentalidad",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Modo",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Popularidad",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Tempo",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Tonalidad",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "Valencia",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "VolumenDb",
                table: "Canciones");
        }
    }
}

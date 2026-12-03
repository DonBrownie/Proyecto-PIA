using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto.Datos.Migrations
{
    public partial class ConservarIdentidadDataset : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AlbumName",
                table: "Canciones",
                type: "longtext",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DatasetId",
                table: "Canciones",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "TimeSignature",
                table: "Canciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SpotifyId",
                table: "Canciones",
                type: "longtext",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "MySqlId",
                table: "Canciones",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Canciones_DatasetId",
                table: "Canciones",
                column: "DatasetId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Canciones_MySqlId",
                table: "Canciones",
                column: "MySqlId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Canciones_MySqlId",
                table: "Canciones");

            migrationBuilder.DropIndex(
                name: "IX_Canciones_DatasetId",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "MySqlId",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "AlbumName",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "DatasetId",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "TimeSignature",
                table: "Canciones");

            migrationBuilder.DropColumn(
                name: "SpotifyId",
                table: "Canciones");
        }
    }
}

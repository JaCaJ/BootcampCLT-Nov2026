using System;
using System.IO;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Productos.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var recurso = typeof(Inicial).Assembly.GetManifestResourceStream(
                "Productos.Infrastructure.Migraciones.Inicial.sql")
                ?? throw new InvalidOperationException("No se encontró el SQL de la migración inicial.");
            using var lector = new StreamReader(recurso);
            migrationBuilder.Sql(lector.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException(
                "La migración inicial puede incorporar una tabla existente; revertirla podría borrar datos previos.");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Productos.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class StockMinimoPorProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "stock_minimo",
                schema: "public",
                table: "productos",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE public.productos
                SET stock_minimo = COALESCE(
                    (SELECT stock_minimo FROM public.config WHERE id = 1),
                    50
                )
                WHERE stock_minimo IS NULL;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "stock_minimo",
                schema: "public",
                table: "productos",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_productos_stock_minimo",
                schema: "public",
                table: "productos",
                sql: "stock_minimo >= 0");

            migrationBuilder.DropTable(
                name: "config",
                schema: "public");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException(
                "No se puede recuperar un mínimo global único a partir de los mínimos por producto.");
        }
    }
}

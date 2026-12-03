using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Productos.Infrastructure.Persistencia.Migraciones;

[DbContext(typeof(ContextoProductos))]
[Migration("20261203020000_NombreProductoUnico")]
public sealed class NombreProductoUnico : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE UNIQUE INDEX ux_productos_nombre_ci
            ON public.productos (lower(btrim(nombre)));
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP INDEX public.ux_productos_nombre_ci;");
    }
}

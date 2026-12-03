using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Productos.Domain.Entidades;

namespace Productos.Infrastructure.Persistencia.Configuraciones;

internal sealed class ConfiguracionProducto : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> configuracion)
    {
        configuracion.ToTable("productos", "public", tabla =>
        {
            tabla.HasCheckConstraint("ck_productos_nombre", "length(btrim(nombre)) > 0");
            tabla.HasCheckConstraint("ck_productos_precio", "precio >= 0");
            tabla.HasCheckConstraint("ck_productos_stock", "stock >= 0");
            tabla.HasCheckConstraint("ck_productos_stock_minimo", "stock_minimo >= 0");
        });
        configuracion.HasKey(producto => producto.Id).HasName("pk_productos");

        configuracion.Property(producto => producto.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        configuracion.Property(producto => producto.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(Producto.LongitudMaximaNombre)
            .IsRequired();

        configuracion.Property(producto => producto.Precio)
            .HasColumnName("precio")
            .HasColumnType("bigint")
            .IsRequired();

        configuracion.Property(producto => producto.Stock)
            .HasColumnName("stock")
            .HasDefaultValue(0)
            .IsRequired();

        configuracion.Property(producto => producto.StockMinimo)
            .HasColumnName("stock_minimo")
            .IsRequired();

        configuracion.Property(producto => producto.CreadoEn)
            .HasColumnName("creado_en")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .IsRequired();

        configuracion.Property(producto => producto.ActualizadoEn)
            .HasColumnName("actualizado_en")
            .HasColumnType("timestamp with time zone")
            .ValueGeneratedOnAddOrUpdate();
    }
}

namespace Productos.Domain.Entidades;

public sealed class Producto
{
    public const int LongitudMaximaNombre = 100;

    private Producto() { }

    public int Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public long Precio { get; private set; }
    public int Stock { get; private set; }
    public int StockMinimo { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime? ActualizadoEn { get; private set; }

    public static Producto Crear(string? nombre, long? precio, int? stock, int? stockMinimo, DateTime creadoEn)
    {
        var (nombreNormalizado, importe, unidades, minimo) = ValidarDatos(nombre, precio, stock, stockMinimo);

        return new Producto
        {
            Nombre = nombreNormalizado,
            Precio = importe,
            Stock = unidades,
            StockMinimo = minimo,
            CreadoEn = creadoEn
        };
    }

    public void Actualizar(string? nombre, long? precio, int? stock, int? stockMinimo)
    {
        var (nombreNormalizado, importe, unidades, minimo) = ValidarDatos(nombre, precio, stock, stockMinimo);
        Nombre = nombreNormalizado;
        Precio = importe;
        Stock = unidades;
        StockMinimo = minimo;
    }

    private static (string Nombre, long Precio, int Stock, int StockMinimo) ValidarDatos(
        string? nombre, long? precio, int? stock, int? stockMinimo)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ExcepcionDominio("El nombre es obligatorio.");

        var nombreNormalizado = nombre.Trim();
        if (nombreNormalizado.Length > LongitudMaximaNombre)
            throw new ExcepcionDominio($"El nombre no puede superar {LongitudMaximaNombre} caracteres.");

        if (precio is not long importe)
            throw new ExcepcionDominio("El precio es obligatorio.");

        if (importe < 0)
            throw new ExcepcionDominio("El precio no puede ser negativo.");

        if (stock is not int unidades)
            throw new ExcepcionDominio("El stock es obligatorio.");
        if (unidades < 0)
            throw new ExcepcionDominio("El stock no puede ser negativo.");

        if (stockMinimo is not int minimo)
            throw new ExcepcionDominio("El stock mínimo es obligatorio.");
        if (minimo < 0)
            throw new ExcepcionDominio("El stock mínimo no puede ser negativo.");

        return (nombreNormalizado, importe, unidades, minimo);
    }
}

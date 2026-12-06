namespace Productos.Application.Productos.Consultas;

public sealed record ProductoListadoRespuesta(
    int Id, string Nombre, long Precio, int Stock, int StockMinimo,
    DateTime CreadoEn, DateTime? ActualizadoEn);

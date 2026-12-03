namespace Productos.Domain;

public sealed class ExcepcionDominio(string mensaje, Exception? causa = null) : Exception(mensaje, causa);

namespace Productos.Domain;

public sealed class ExcepcionDominio(string mensaje) : Exception(mensaje);

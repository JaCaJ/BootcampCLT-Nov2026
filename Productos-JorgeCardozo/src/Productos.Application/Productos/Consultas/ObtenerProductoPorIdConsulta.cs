using Productos.Application.Abstracciones.Datos;
using Productos.Application.Abstracciones.Mensajeria;
using Productos.Application.Productos.Comandos;

namespace Productos.Application.Productos.Consultas;

public sealed record ObtenerProductoPorIdConsulta(int Id) : IConsulta<ProductoListadoRespuesta>;

internal sealed class ManejadorObtenerProductoPorId(IAlmacenLecturaProductos almacenLectura)
    : IManejadorConsulta<ObtenerProductoPorIdConsulta, ProductoListadoRespuesta>
{
    public async Task<ProductoListadoRespuesta> Manejar(
        ObtenerProductoPorIdConsulta consulta, CancellationToken cancelacion)
    {
        return await almacenLectura.ObtenerPorIdAsync(consulta.Id, cancelacion)
            ?? throw new ProductoNoEncontradoException(consulta.Id);
    }
}

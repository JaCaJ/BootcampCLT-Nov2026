using FluentValidation;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Comandos;

internal sealed class ActualizarProductoComandoValidador : AbstractValidator<ActualizarProductoComando>
{
    public ActualizarProductoComandoValidador()
    {
        RuleFor(comando => comando.Id)
            .GreaterThan(0).WithMessage("El id debe ser mayor que cero.");
        RuleFor(comando => comando.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(Producto.LongitudMaximaNombre)
            .WithMessage($"El nombre no puede superar {Producto.LongitudMaximaNombre} caracteres.");
        RuleFor(comando => comando.Precio)
            .NotNull().WithMessage("El precio es obligatorio.")
            .GreaterThanOrEqualTo(0).WithMessage("El precio no puede ser negativo.");
        RuleFor(comando => comando.Stock)
            .NotNull().WithMessage("El stock es obligatorio.")
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo.");
        RuleFor(comando => comando.StockMinimo)
            .NotNull().WithMessage("El stock mínimo es obligatorio.")
            .GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");
    }
}

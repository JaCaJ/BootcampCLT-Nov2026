using FluentValidation;
using Productos.Domain.Entidades;

namespace Productos.Application.Productos.Comandos;

internal sealed class ActualizarProductoComandoValidador : AbstractValidator<ActualizarProductoComando>
{
    public ActualizarProductoComandoValidador()
    {
        RuleFor(comando => comando.Id)
            .GreaterThan(0).WithMessage("El id debe ser mayor que cero.");
        RuleFor(comando => comando)
            .Must(c => c.Nombre is not null || c.Precio.HasValue || c.Stock.HasValue || c.StockMinimo.HasValue)
            .WithMessage("Debe enviar al menos un campo para actualizar.")
            .When(c => c.EsParcial);
        RuleFor(comando => comando.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(Producto.LongitudMaximaNombre)
            .WithMessage($"El nombre no puede superar {Producto.LongitudMaximaNombre} caracteres.")
            .When(c => !c.EsParcial || c.Nombre is not null);
        RuleFor(comando => comando.Precio)
            .NotNull().WithMessage("El precio es obligatorio.")
            .GreaterThanOrEqualTo(0).WithMessage("El precio no puede ser negativo.")
            .When(c => !c.EsParcial || c.Precio.HasValue);
        RuleFor(comando => comando.Stock)
            .NotNull().WithMessage("El stock es obligatorio.")
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo.")
            .When(c => !c.EsParcial || c.Stock.HasValue);
        RuleFor(comando => comando.StockMinimo)
            .NotNull().WithMessage("El stock mínimo es obligatorio.")
            .GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.")
            .When(c => !c.EsParcial || c.StockMinimo.HasValue);
    }
}

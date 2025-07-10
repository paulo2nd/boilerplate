using FluentValidation;
using OrderService.Application.Orders.Dtos;

namespace OrderService.Application.Orders.Commands.CreateOrder;

/// <summary>
/// Validador para o <see cref="ShippingAddressDto"/>.
/// </summary>
public class ShippingAddressDtoValidator : AbstractValidator<ShippingAddressDto>
{
  public ShippingAddressDtoValidator()
  {
    RuleFor(x => x.Street).NotEmpty().MaximumLength(200).WithMessage("A rua é obrigatória e deve ter no máximo 200 caracteres.");
    RuleFor(x => x.City).NotEmpty().MaximumLength(100).WithMessage("A cidade é obrigatória e deve ter no máximo 100 caracteres.");
    RuleFor(x => x.State).NotEmpty().MaximumLength(100).WithMessage("O estado é obrigatório e deve ter no máximo 100 caracteres.");
    RuleFor(x => x.ZipCode).NotEmpty().MaximumLength(20).WithMessage("O CEP é obrigatório e deve ter no máximo 20 caracteres.");
    RuleFor(x => x.Country).NotEmpty().MaximumLength(100).WithMessage("O país é obrigatório e deve ter no máximo 100 caracteres.");
  }
}
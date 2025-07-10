using FluentValidation;
using OrderService.Application.Orders.Dtos;

namespace OrderService.Application.Orders.Commands.CreateOrder;

/// <summary>
/// Validador para o comando de criação de pedido.
/// </summary>
public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
  public CreateOrderCommandValidator()
  {
    RuleFor(x => x.CustomerId).NotEmpty();
    RuleFor(x => x.ShippingAddress).NotNull().SetValidator(new ShippingAddressDtoValidator());
    RuleFor(x => x.Items).NotEmpty().WithMessage("O pedido deve conter pelo menos um item.");
    RuleForEach(x => x.Items).SetValidator(new OrderItemDtoValidator());
  }
}

/// <summary>
///  Validador para o DTO de endereço de envio.
/// </summary>
public class OrderItemDtoValidator : AbstractValidator<OrderItemDto>
{
  public OrderItemDtoValidator()
  {
    RuleFor(x => x.ProductId).NotEmpty();
    RuleFor(x => x.Quantity).GreaterThan(0);
    RuleFor(x => x.Price).GreaterThan(0);
  }
}
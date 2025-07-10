using MediatR;
using OrderService.Application.Abstractions;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;
using OrderService.Domain.Primitives;
using OrderService.Domain.ValueObjects;

namespace OrderService.Application.Orders.Commands.CreateOrder;

/// <summary>
/// Manipulador de comando para criar um novo pedido.
/// </summary>
public class CreateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork, IAddressService addressService) : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
  private readonly IOrderRepository _orderRepository = orderRepository;
  private readonly IUnitOfWork _unitOfWork = unitOfWork;
  private readonly IAddressService _addressService = addressService;

  public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
  {
    // Aqui poderíamos ter validações de negócio que retornam uma falha.
    /* Exemplo:
     if (await _customerRepository.GetByIdAsync(request.CustomerId) is null)
  {
         return Result.Failure<Guid>(new Error("Customer.NotFound", "O cliente especificado não foi encontrado."));
     }
    */

    // Tenta obter o endereço a partir do CEP usando nosso serviço resiliente.
    var addressResult = await _addressService.GetAddressFromZipCodeAsync(
            request.ShippingAddress.ZipCode, cancellationToken);

      // Se a busca pelo CEP falhar, usa o endereço fornecido pelo usuário como fallback.
      // Se a busca for bem-sucedida, usa o endereço retornado pelo ViaCEP.
      var finalShippingAddress = addressResult.IsSuccess
          ? addressResult.Value
          : new ShippingAddress(
              request.ShippingAddress.Street,
              request.ShippingAddress.City,
              request.ShippingAddress.State,
              request.ShippingAddress.ZipCode,
              request.ShippingAddress.Country);

    var order = Order.Create(request.CustomerId, finalShippingAddress);
    foreach (var itemDto in request.Items)
    {
      order.AddItem(itemDto.ProductId, itemDto.Quantity, itemDto.Price);
    }

    _orderRepository.Add(order);
    await _unitOfWork.SaveChangesAsync(cancellationToken);

    // Retorna um resultado de sucesso contendo o ID do pedido.
    return order.Id; // A conversão implícita transforma isso em Result.Success(order.Id)
  }
}
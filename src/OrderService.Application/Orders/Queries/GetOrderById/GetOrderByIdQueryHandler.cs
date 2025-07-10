using MediatR;
using OrderService.Application.Orders.Dtos;
using OrderService.Application.Orders.Mapping;
using OrderService.Domain.Errors;
using OrderService.Domain.Primitives;
using OrderService.Domain.Repositories;

namespace OrderService.Application.Orders.Queries.GetOrderById;

/// <summary>
/// Manipulador de consulta para obter um pedido pelo ID.
/// </summary>
public class GetOrderByIdQueryHandler(IOrderRepository orderRepository, OrderMapper orderMapper) : IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
{
  private readonly IOrderRepository _orderRepository = orderRepository;
  private readonly OrderMapper _orderMapper = orderMapper;

  public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
  {
    var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken);

    if (order is null)
    {
      return Result.Failure<OrderDto>(OrderErrors.NotFound);
    }

    var orderDto = _orderMapper.Map(order);

    return orderDto; // A conversão implícita cria o Result.Success(orderDto)
  }
}
using OrderService.Application.Orders.Dtos;
using OrderService.Domain.Entities;

namespace OrderService.Application.Common.Mapping;

/// <summary>
/// IMapper é uma interface genérica para mapear entidades do domínio para DTOs.
/// </summary>
internal interface IMapper<in TEntity, out TDto> where TEntity : class
{
  TDto Map(TEntity entity);
}
using FluentAssertions;
using OrderService.Domain.Entities;
using OrderService.Domain.ValueObjects;
using OrderService.Domain.Enums;
using OrderService.Domain.Orders.Events;

namespace OrderService.Domain.Tests.Aggregates;

public class OrderTests
{
  [Fact]
  public void Create_Should_InitializeOrderCorrectly_And_RaiseEvent()
  {
    // Arrange
    var customerId = Guid.NewGuid();
    var shippingAddress = new ShippingAddress("456 Oak Ave", "Otherplace", "Otherstate", "67890", "USA");

    // Act
    var order = Order.Create(customerId, shippingAddress);

    // Assert
    order.Should().NotBeNull();
    order.CustomerId.Should().Be(customerId);
    order.ShippingAddress.Should().Be(shippingAddress);
    order.Status.Should().Be(OrderStatus.Pending);
    order.Items.Should().BeEmpty();
    order.TotalAmount.Should().Be(0);

    // Verifica se o evento de domínio foi levantado
    var domainEvents = order.PullDomainEvents();
    domainEvents.Should().HaveCount(1);
    var orderCreatedEvent = domainEvents.First() as OrderCreatedEvent;
    orderCreatedEvent.Should().NotBeNull();
    orderCreatedEvent!.OrderId.Should().Be(order.Id);
  }

  [Fact]
  public void AddItem_Should_UpdateTotalAmountCorrectly()
  {
    var shippingAddress = new ShippingAddress("123 Main St", "Anytown", "Anystate", "12345", "USA");
    // Arrange
    var order = Order.Create(Guid.NewGuid(),shippingAddress);
    var productId1 = Guid.NewGuid();
    var productId2 = Guid.NewGuid();

    // Act
    order.AddItem(productId1, 2, 10.50m); // 2 * 10.50 = 21.00
    order.AddItem(productId2, 3, 5.00m);  // 3 * 5.00 = 15.00

    // Assert
    order.Items.Should().HaveCount(2);
    order.TotalAmount.Should().Be(36.00m); // 21.00 + 15.00
  }
}
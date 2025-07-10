using FluentAssertions;
using Moq;
using OrderService.Application.Abstractions;
using OrderService.Application.Orders.Commands.CreateOrder;
using OrderService.Application.Orders.Dtos;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;
using OrderService.Domain.ValueObjects;
using OrderService.Domain.Primitives;

namespace OrderService.Application.Tests.Orders.Commands;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _mockOrderRepository;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IAddressService> _mockAddressService;
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _mockOrderRepository = new Mock<IOrderRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockAddressService = new Mock<IAddressService>();

        // Injeta os mocks no construtor do handler
        _handler = new CreateOrderCommandHandler(
            _mockOrderRepository.Object,
            _mockUnitOfWork.Object,
            _mockAddressService.Object);
    }

    [Fact]
    public async Task Handle_Should_CreateOrder_And_SaveChanges_And_ReturnSuccessResult()
    {
        // Arrange
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            new ShippingAddressDto("123 Test St", "Testville", "Testland", "54321", "TS"),
            [new(Guid.NewGuid(), 1, 100)]);

        _mockAddressService
            .Setup(s => s.GetAddressFromZipCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<ShippingAddress>(new Error("Test.Error", "Simulating a failure to use fallback address")));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();

        _mockOrderRepository.Verify(
            repo => repo.Add(It.Is<Order>(o =>
                o.CustomerId == command.CustomerId &&
                o.ShippingAddress.Street == command.ShippingAddress.Street
            )),
            Times.Once);

        _mockUnitOfWork.Verify(
            uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
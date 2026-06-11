using Moq;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Enums;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Order;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Services.Order;

namespace Plataforma.Tests.Services.Order
{
    public class PutCloseOrderServiceTests
    {
        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly Mock<IOrderItemRepository> _orderItemRepositoryMock;
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly OrderService _orderService;

        public PutCloseOrderServiceTests()
        {
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _orderItemRepositoryMock = new Mock<IOrderItemRepository>();
            _productRepositoryMock = new Mock<IProductRepository>();
            _orderService = new OrderService(_orderRepositoryMock.Object, _orderItemRepositoryMock.Object, _productRepositoryMock.Object);

        }

        [Fact]
        public async Task PutCloseOrder_ReturnsError_WhenOrderNotFound()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _orderRepositoryMock
                .Setup(x => x.GetOrders(It.Is<OrderFilterRequest>(f => f.Id == orderId)))
                .ReturnsAsync(new List<OrderEntity>());

            // Act
            var result = await _orderService.PutCloseOrder(orderId);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Pedido Inválido ou inexistente", result.Message);
        }

        [Fact]
        public async Task PutCloseOrder_ReturnsSuccess_WhenOrderIsClosed()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _orderRepositoryMock
                .Setup(x => x.GetOrders(It.Is<OrderFilterRequest>(f => f.Id == orderId)))
                .ReturnsAsync(new List<OrderEntity> { new OrderEntity { Id = orderId } });

            _orderRepositoryMock
                .Setup(x => x.PutStatusOrder(orderId, OrderEnum.Closed))
                .ReturnsAsync(true);

            // Act
            var result = await _orderService.PutCloseOrder(orderId);

            // Assert
            Assert.True(result.Success);
        }
    }
}

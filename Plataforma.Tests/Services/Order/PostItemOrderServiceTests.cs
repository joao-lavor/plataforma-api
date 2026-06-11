using Moq;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Order;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Services.Order;

namespace Plataforma.Tests.Services.Order
{
    public class PostItemOrderServiceTests
    {

        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly Mock<IOrderItemRepository> _orderItemRepositoryMock;
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly OrderService _orderService;

        public PostItemOrderServiceTests()
        {
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _orderItemRepositoryMock = new Mock<IOrderItemRepository>();
            _productRepositoryMock = new Mock<IProductRepository>();
            _orderService = new OrderService(
                _orderRepositoryMock.Object,
                _orderItemRepositoryMock.Object, 
                _productRepositoryMock.Object);
        }

        [Fact]
        public async Task PostOrderItem_ReturnsError_WhenOrderNotFound()
        {
            // Arrange
            var request = new OrderItemPostRequest
            {
                OrderId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                Description = "Item",
                Price = 100,
                Quantity = 1,
                Total = 100
            };

            _orderRepositoryMock
                .Setup(x => x.GetOrders(It.Is<OrderFilterRequest>(f => f.Id == request.OrderId)))
                .ReturnsAsync(new List<OrderEntity>());

            // Act
            var result = await _orderService.PostOrderItem(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Pedido Inválido ou inexistente", result.Message);
        }

        [Fact]
        public async Task PostOrderItem_ReturnsError_WhenProductNotFound()
        {
            // Arrange
            var request = new OrderItemPostRequest
            {
                OrderId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                Description = "Item",
                Price = 100,
                Quantity = 1,
                Total = 100
            };

            _orderRepositoryMock
                .Setup(x => x.GetOrders(It.Is<OrderFilterRequest>(f => f.Id == request.OrderId)))
                .ReturnsAsync(new List<OrderEntity> { new OrderEntity() });

            _productRepositoryMock
                .Setup(x => x.GetProductById(request.ProductId))
                .ReturnsAsync((ProductEntity)null!);

            // Act
            var result = await _orderService.PostOrderItem(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Produto Inválido ou inexistente", result.Message);
        }

        [Fact]
        public async Task PostOrderItem_ReturnsSuccess_WhenItemIsAdded()
        {
            // Arrange
            var request = new OrderItemPostRequest
            {
                OrderId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                Description = "Item",
                Price = 100,
                Quantity = 1,
                Total = 100
            };

            _orderRepositoryMock
                .Setup(x => x.GetOrders(It.Is<OrderFilterRequest>(f => f.Id == request.OrderId)))
                .ReturnsAsync(new List<OrderEntity> { new OrderEntity() });

            _productRepositoryMock
                .Setup(x => x.GetProductById(request.ProductId))
                .ReturnsAsync(new ProductEntity { Id = request.ProductId });

            _orderItemRepositoryMock
                .Setup(x => x.PostOrderItem(It.IsAny<OrderItemEntity>()))
                .ReturnsAsync(true);

            // Act
            var result = await _orderService.PostOrderItem(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Item de Pedido Cadastrado com sucesso!", result.Message);
        }
    }
}

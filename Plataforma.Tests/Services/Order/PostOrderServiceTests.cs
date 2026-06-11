using Moq;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Enums;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Order;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Services.Order;


namespace Plataforma.Tests.Services.Order
{
    public class PostOrderServiceTests
    {

        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly Mock<IOrderItemRepository> _orderItemRepositoryMock;
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly OrderService _orderService;

        public PostOrderServiceTests()
        {
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _orderItemRepositoryMock = new Mock<IOrderItemRepository>();
            _productRepositoryMock = new Mock<IProductRepository>();
            _orderService = new OrderService(_orderRepositoryMock.Object,_orderItemRepositoryMock.Object,_productRepositoryMock.Object);

        }

        [Fact]
        public async Task PostOrder_ReturnsError_WhenDocumentIsEmpty()
        {
            // Arrange
            var request = new OrderPostRequest
            {
                Document = "",
                Total = 100,
                Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = Guid.NewGuid(), Description = "Item", Price = 100, Quantity = 1, Total = 100 } }
            };

            // Act
            var result = await _orderService.PostOrder(request);

            // Assert
            Assert.False(result.Success);
            Assert.False(string.IsNullOrWhiteSpace(result.Message));
        }

        [Fact]
        public async Task PostOrder_ReturnsError_WhenProductIsInvalid()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var request = new OrderPostRequest
            {
                Document = "49524134896",
                Total = 100,
                Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = productId, Description = "Item", Price = 100, Quantity = 1, Total = 100 } }
            };

            _productRepositoryMock
                .Setup(x => x.GetProductById(productId))
                .ReturnsAsync((ProductEntity)null!);

            // Act
            var result = await _orderService.PostOrder(request);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("inválidos", result.Message);
        }

        [Fact]
        public async Task PostOrder_ReturnsSuccess_WhenOrderIsCreated()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var request = new OrderPostRequest
            {
                Document = "49524134896",
                Total = 100,
                Status = OrderEnum.Pending,
                Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = productId, Description = "Item", Price = 100, Quantity = 1, Total = 100 } }
            };

            _productRepositoryMock
                .Setup(x => x.GetProductById(productId))
                .ReturnsAsync(new ProductEntity { Id = productId });

            _orderRepositoryMock
                .Setup(x => x.PostOrder(It.IsAny<OrderEntity>()))
                .ReturnsAsync(true);

            _orderItemRepositoryMock
                .Setup(x => x.PostOrderItem(It.IsAny<OrderItemEntity>()))
                .ReturnsAsync(true);

            // Act
            var result = await _orderService.PostOrder(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Pedido Cadastrado com sucesso!", result.Message);
        }

    }
}


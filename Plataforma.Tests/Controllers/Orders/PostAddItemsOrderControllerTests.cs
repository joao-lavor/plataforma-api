using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Interfaces.Order;

namespace Plataforma.Tests.Controllers.Orders
{
    public class PostAddItemsOrderControllerTests
    {
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly OrderController _orderController;

        public PostAddItemsOrderControllerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _orderController = new OrderController(_orderServiceMock.Object);
        }

        [Fact]
        public async Task PostOrderItem_ReturnsOk_WhenItemIsAdded()
        {
            // Arrange
            var request = new OrderItemPostRequest
            {
                OrderId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                Description = "Produto Teste",
                Price = 50,
                Quantity = 2,
                Total = 100
            };

            var serviceResult = new DeafultMessage(request.OrderId.ToString(), "Item adicionado com sucesso!", true);

            _orderServiceMock
                .Setup(x => x.PostOrderItem(request))
                .ReturnsAsync(serviceResult);

            // Act
            var result = await _orderController.PostOrderItem(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<DeafultMessage>(okResult.Value);
            Assert.True(value.Success);
            Assert.Equal("Item adicionado com sucesso!", value.Message);
        }

        //---------------------------- RETURN BADREQUEST -----------------------------------------


        [Fact]
        public async Task PostOrderItem_ReturnsBadRequest_WhenItemIsInvalid()
        {
            // Arrange
            var request = new OrderItemPostRequest
            {
                OrderId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                Description = "Produto Teste",
                Price = 50,
                Quantity = 2,
                Total = 100
            };

            _orderServiceMock
                .Setup(x => x.PostOrderItem(request))
                .ReturnsAsync(new DeafultMessage("", "Falha ao adicionar item!", false));

            // Act
            var result = await _orderController.PostOrderItem(request);

            // Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Falha ao adicionar item!", badResult.Value);
        }
    }

}

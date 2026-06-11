using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.Interfaces.Order;

namespace Plataforma.Tests.Controllers.Orders
{
    public class PutCloseOrderControllerTests
    {
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly OrderController _orderController;

        public PutCloseOrderControllerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _orderController = new OrderController(_orderServiceMock.Object);
        }

        [Fact]
        public async Task CloseOrder_ReturnsBadRequest_WhenOrderDoesNotExist()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _orderServiceMock
                .Setup(x => x.PutCloseOrder(orderId))
                .ReturnsAsync(new DeafultMessage(orderId.ToString(), "Pedido fechado com sucesso!", true));

            // Act
            var result = await _orderController.CloseOrder(orderId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<DeafultMessage>(okResult.Value);
            Assert.True(value.Success);
            Assert.Equal(orderId.ToString(), value.Id);
            Assert.Equal("Pedido fechado com sucesso!", value.Message);
        }

        //-------------------------------- RETURN BADREQUEST -------------------------------

        [Fact]
        public async Task CloseOrder_ReturnsBadRequest_WhenOrderNotFound()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _orderServiceMock
                .Setup(x => x.PutCloseOrder(orderId))
                .ReturnsAsync(new DeafultMessage("", "Falha ao fechar pedido!", false));

            // Act
            var result = await _orderController.CloseOrder(orderId);

            // Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Falha ao fechar pedido!", badResult.Value);
            Assert.Equal(400, badResult.StatusCode);
        }

    }
}

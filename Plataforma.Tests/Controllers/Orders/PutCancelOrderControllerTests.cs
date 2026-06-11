using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.Interfaces.Order;

namespace Plataforma.Tests.Controllers.Orders
{
    public class PutCancelOrderControllerTests
    {
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly OrderController _orderController;

        public PutCancelOrderControllerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _orderController = new OrderController(_orderServiceMock.Object);
        }

        [Fact]
        public async Task CancelOrder_ReturnsOk_WhenOrderIsCanceled()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _orderServiceMock
                .Setup(x => x.PutCancelOrder(orderId))
                .ReturnsAsync(new DeafultMessage(orderId.ToString(), "Pedido cancelado com sucesso!", true));

            // Act
            var result = await _orderController.CancelOrder(orderId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<DeafultMessage>(okResult.Value);
            Assert.True(value.Success);
            Assert.Equal(orderId.ToString(), value.Id);
        }

        //------------------------------ RETURNS BADREQUEST ---------------------------------------

        [Fact]
        public async Task CancelOrder_ReturnsBadRequest_WhenOrderNotFound()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _orderServiceMock
                .Setup(x => x.PutCancelOrder(orderId))
                .ReturnsAsync(new DeafultMessage("", "Falha ao cancelar pedido!", false));

            // Act
            var result = await _orderController.CancelOrder(orderId);

            // Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Falha ao cancelar pedido!", badResult.Value);
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Interfaces.Order;

namespace Plataforma.Tests.Controllers.Orders
{
    public class GetOrderControllerTests
    {
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly OrderController _orderController;

        public GetOrderControllerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _orderController = new OrderController(_orderServiceMock.Object);
        }

        [Fact]
        public async Task GetOrders_ReturnsOk_WhenOrdersExist()
        {
            // Arrange
            var filter = new OrderFilterRequest { Document = "49524134896" };
            var orders = new List<OrderView> { new OrderView() };

            _orderServiceMock
                .Setup(x => x.GetOrders(filter))
                .ReturnsAsync(orders);

            // Act
            var result = await _orderController.GetOrders(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<List<OrderView>>(okResult.Value);

            Assert.Single(value);
            Assert.Equal(orders, value);
        }

        //---------------------------- RETURN BADREQUEST -----------------------------------------

        [Fact]
        public async Task GetOrders_ReturnsNoContent_WhenNoOrdersExist()
        {
            // Arrange
            var filter = new OrderFilterRequest { Document = "49524134896" };

            _orderServiceMock
                .Setup(x => x.GetOrders(filter))
                .ReturnsAsync(new List<OrderView>());

            // Act
            var result = await _orderController.GetOrders(filter);

            // Assert
            var noContent = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContent.StatusCode);
        }

    }
}

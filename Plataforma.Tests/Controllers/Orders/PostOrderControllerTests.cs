using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Enums;
using Plataforma.Core.Interfaces.Order;

namespace Plataforma.Tests.Controllers.Orders
{
    public class PostOrderControllerTests
    {
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly OrderController _orderController;

        public PostOrderControllerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _orderController = new OrderController(_orderServiceMock.Object);
        }

        [Fact]
        public async Task PostOrder_ReturnsOk_WhenOrderIsCreated()
        {
            // Arrange
            var request = new OrderPostRequest
            {
                Document = "49524134896",
                Total = 100,
                Status = OrderEnum.Pending,
                Items = new List<OrderItemRequest>
                {
                    new OrderItemRequest
                    {
                        ProductId = Guid.NewGuid(),
                        Description = "Produto Teste",
                        Price = 50,
                        Quantity = 2,
                        Total = 100
                    }
                }
            };

            var serviceResult = new DeafultMessage(Guid.NewGuid().ToString(), "Pedido criado com sucesso!", true);

            _orderServiceMock
                .Setup(x => x.PostOrder(request))
                .ReturnsAsync(serviceResult);

            // Act
            var result = await _orderController.PostOrder(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<DeafultMessage>(okResult.Value);
            Assert.Equal(serviceResult.Id, value.Id);
            Assert.Equal("Pedido criado com sucesso!", value.Message);
            Assert.True(value.Success);
            
        }

        //---------------------------- RETURN BADREQUEST -----------------------------------------


        [Fact]
        public async Task PostOrder_ReturnsBadRequest_WhenOrderIsInvalid()
        {
            // Arrange
            var request = new OrderPostRequest
            {
                Document = "49524134896",
                Total = 100,
                Status = OrderEnum.Pending,
                Items = new List<OrderItemRequest>()
            };

            _orderServiceMock
                .Setup(x => x.PostOrder(request))
                .ReturnsAsync(new DeafultMessage("", "Falha ao criar pedido!", false));

            // Act
            var result = await _orderController.PostOrder(request);

            // Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Falha ao criar pedido!", badResult.Value);
        }
    }
}

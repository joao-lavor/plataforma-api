using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.Interfaces.Customer;

namespace Plataforma.Tests.Controllers.Customers
{
    public class DeleteCustomerControllerTests
    {
        private readonly Mock<ICustomerService> _customerServiceMock;
        private readonly CustomerController _customerController;

        public DeleteCustomerControllerTests()
        {
            _customerServiceMock = new Mock<ICustomerService>();
            _customerController = new CustomerController(_customerServiceMock.Object);
        }

        [Fact]
        public async Task DeleteCustomer_ReturnsOk_WhenCustomerExists()
        {
            //Arrange
            var customerId = Guid.NewGuid().ToString();

            _customerServiceMock
                .Setup(x => x.DeleteCustomer(customerId))
                .ReturnsAsync(new DeafultMessage(customerId, "Cliente excluído com sucesso!", true));

            //Act
            var result = await _customerController.DeleteCustomer(customerId);

            //Assert 
            var okResult = Assert.IsType<OkObjectResult>(result);

            var value = Assert.IsType<DeafultMessage>(okResult.Value);

            Assert.Equal("Cliente excluído com sucesso!", value.Message);
            Assert.True(value.Success);
            Assert.Equal(customerId, value.Id);
        }

        //------------------------- RETURN BAD REQUEST ---------------------------------
        [Fact]
        public async Task DeleteCustomer_ReturnsBadRequest_WhenCustomerDoesNotExists()
        {
            //Arrange
            var customerId = Guid.NewGuid().ToString();

            _customerServiceMock
                .Setup(x => x.DeleteCustomer(customerId))
                .ReturnsAsync(new DeafultMessage(customerId, "Falha ao excluir cliente", false));

            //Act
            var result = await _customerController.DeleteCustomer(customerId);

            //Assert 
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Falha ao excluir cliente", badResult.Value);
        }

    }
}

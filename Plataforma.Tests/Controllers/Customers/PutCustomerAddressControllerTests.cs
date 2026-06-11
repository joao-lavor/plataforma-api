using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Interfaces.Customer;

namespace Plataforma.Tests.Controllers.Customers
{
    public class PutCustomerAddressControllerTests
    {

        private readonly Mock<ICustomerService> _customerServiceMock;
        private readonly CustomerController _customerController;
        public PutCustomerAddressControllerTests()
        {
            _customerServiceMock = new Mock<ICustomerService>();
            _customerController = new CustomerController(_customerServiceMock.Object);
        }

        [Fact]
        public async Task PutAddressCustomer_ResultOk_WhenAddressExist()
        {
            //Arrange
            var customerId = Guid.NewGuid().ToString();
            var customerAddress = new CustomerPutAddressRequest
            {
                ZipCode = "03965010",
                Street = "Rua Dr Raul Manso Sayão Filho",
                Number = "451",
                Complement = "",
                Neighborhood = "São Mateus",
                City = "São Paulo",
                State = "SP"
            };

            _customerServiceMock
                .Setup(x => x.PutCustomerAddress(customerId, customerAddress))
                .ReturnsAsync(new DeafultMessage(customerId, "Endereço salvo com sucesso!", true));

            //Act
            var result = await _customerController.PutCustomerAddress(customerId, customerAddress);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<DeafultMessage>(okResult.Value);
            Assert.Equal("Endereço salvo com sucesso!", value.Message);
            Assert.True(value.Success);
            Assert.Equal(customerId, value.Id);
        }

        //---------------------------- RETURN BADREQUEST -------------------------------

        [Fact]
        public async Task PutAddressCustomer_BadRequest_WhenAddressDoesNotExist()
        {
            //Arrange
            var customerId = Guid.NewGuid().ToString();
            var customerAddress = new CustomerPutAddressRequest
            {
                ZipCode = "03965010",
                Street = "Rua Dr Raul Manso Sayão Filho",
                Number = "451",
                Complement = "",
                Neighborhood = "São Mateus",
                City = "São Paulo",
                State = "SP"
            };

            _customerServiceMock
                .Setup(x => x.PutCustomerAddress(customerId, customerAddress))
                .ReturnsAsync(new DeafultMessage("" , "Falha ao atualizar endereço do cliente", false));

            //Act
            var result = await _customerController.PutCustomerAddress(customerId, customerAddress);

            //Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Falha ao atualizar endereço do cliente", badResult.Value);
           
        }
    }
}

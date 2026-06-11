using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Interfaces.Customer;


namespace Plataforma.Tests.Controllers.Customers
{
    public class PutCustomerControllerTests
    {
        private readonly Mock<ICustomerService> _customerServiceMock;
        private readonly CustomerController _customerController;

        public PutCustomerControllerTests()
        {
            _customerServiceMock = new Mock<ICustomerService>();
            _customerController = new CustomerController(_customerServiceMock.Object);
        }
        [Fact]
        public async Task PutCustomer_ReturnsOk_WhenCustomerExists()
        {
            //Arrange
            var customer = new CustomerPutRequest
            {
                Id = Guid.NewGuid(),
                Name = "Joao Silva",
                BirthDate = DateTime.Now,
                Document = "49524134896",
                IsActive = true,
                Email = "joao@email.com",
                ZipCode = "03965010",
                Street = "Rua Teste",
                Number = "123",
                Complement = "",
                Neighborhood = "São Mateus",
                State = "SP",
                City = "São Paulo"
            };

            _customerServiceMock
                .Setup(x => x.PutCustomer(customer))
                .ReturnsAsync(new DeafultMessage(customer.Id.ToString(), "Cliente Atualizado com sucesso!",true));
            
            //Act
            var result = await _customerController.PutCustomer(customer);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var value = Assert.IsType<DeafultMessage>(okResult.Value)   ;
            Assert.Equal(customer.Id.ToString(), value.Id);
            Assert.Equal("Cliente Atualizado com sucesso!", value.Message);
        }

        //------------------- RETURN BAD REQUEST ---------------------------

        [Fact]
        public async Task PutCustomer_ReturnsBadRequest_WhenCustomerDoesNotExist()
        {
            //Arrange
            var customer = new CustomerPutRequest
            {
                Id = Guid.NewGuid(),
                Name = "Joao Silva",
                BirthDate = DateTime.Now,
                Document = "49524134896",
                IsActive = true,
                Email = "joao@email.com",
                ZipCode = "03965010",
                Street = "Rua Teste",
                Number = "123",
                Complement = "",
                Neighborhood = "São Mateus",
                State = "SP",
                City = "São Paulo"
            };

            _customerServiceMock
                .Setup(x => x.PutCustomer(customer))
                .ReturnsAsync(new DeafultMessage(customer.Id.ToString(), PlataformaErrors.Customer_Put_cannot_Be_Save.GetDescription(), false));

            //Act
            var result = await _customerController.PutCustomer(customer);

            //Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(PlataformaErrors.Customer_Put_cannot_Be_Save.GetDescription(), badResult.Value);
        }
    }
}

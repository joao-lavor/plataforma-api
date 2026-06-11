using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Interfaces.Customer;

namespace Plataforma.Tests.Controllers.Customers
{
    public class PostCustomerControllerTests
    {
        private readonly Mock<ICustomerService> _customerServiceMock;
        private readonly CustomerController _customerController;
        public PostCustomerControllerTests()
        {
            _customerServiceMock = new Mock<ICustomerService>();
            _customerController = new CustomerController(_customerServiceMock.Object);
        }

        [Fact]
        public async Task PostCustomer_SuccessOK()
        {
            //Arrange
            var request = new CustomerPostRequest
            {
                Name = "Joao",
                Email = "joaolavor.dev@gmail.com",
                BirthDate = DateTime.Now,
                City = "SP",
                Complement = "",
                Document = "49524134896",
                IsActive = true,
                Neighborhood = "São Mateus",
                Number = "451",
                State = "SP",
                Street = "Rua Dr raul manso sayão filho",
                ZipCode = "03965010"
            };

            var serviceResult = new DeafultMessage(Guid.NewGuid().ToString(), "Cliente Cadastrado com sucesso!", true);

            _customerServiceMock
                .Setup(x => x.PostCustomer(request))
                .ReturnsAsync(serviceResult);

            //Act
            var result = await _customerController.PostCustomer(request);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(serviceResult, okResult.Value);
            Assert.Equal(okResult.StatusCode, 200);


        }

        [Fact]
        public async Task PostCustomer_Error()
        {
            //Arrange
            var request = new CustomerPostRequest
            {
                Name = "Joao",
                Email = "joaolavor.dev@gmail.com",
                BirthDate = DateTime.Now,
                City = "SP",
                Complement = "",
                Document = "49524134896",
                IsActive = true,
                Neighborhood = "São Mateus",
                Number = "451",
                State = "SP",
                Street = "Rua Dr raul manso sayão filho",
                ZipCode = "03965010"
            };

            var serviceResult = new DeafultMessage("", "Falha ao cadastrar cliente!", false);

            _customerServiceMock
                .Setup(x => x.PostCustomer(request))
                .ReturnsAsync(serviceResult);

            //Act
            var result = await _customerController.PostCustomer(request);

            //Assert
            var errorResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(serviceResult.Message, errorResult.Value);
            Assert.Equal(errorResult.StatusCode, 400);


        }
    }
}

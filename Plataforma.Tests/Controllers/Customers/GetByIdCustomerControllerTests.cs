using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Interfaces.Customer;

namespace Plataforma.Tests.Controllers.Customers
{
    public class GetByIdCustomerControllerTests
    {
        private readonly Mock<ICustomerService> _customerServiceMock;
        private readonly CustomerController _customerController;

        public GetByIdCustomerControllerTests()
        {
            _customerServiceMock = new Mock<ICustomerService>();
            _customerController = new CustomerController(_customerServiceMock.Object);
        }

        [Fact]
        //Give - When - Then
        public async Task GetCustomerById_ReturnsOk_WhenCustomerExists()
        {
            //Arrange
            var id = Guid.NewGuid().ToString();
            var customer = new CustomerEntity
            {
                Id = Guid.NewGuid(),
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

            _customerServiceMock
                .Setup(x => x.GetCustomerById(id))
                .ReturnsAsync(customer);

            //Act
            var result = await _customerController.GetCustomerById(id);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(customer, okResult.Value);
            
        }
        [Fact]
        public async Task GetCustomerById_ReturnsNoContent_WhenCustomerNotFound()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();

            _customerServiceMock
                .Setup(x => x.GetCustomerById(id))
                .ReturnsAsync((CustomerEntity)null!);

            // Act
            var result = await _customerController.GetCustomerById(id);

            // Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Interfaces.Customer;
using Plataforma.Core.Services.Customer;

namespace Plataforma.Tests.Controllers.Customers
{
    public class GetCustomerControllerTests
    {
        private readonly Mock<ICustomerService> _customerServiceMock;
        private readonly CustomerController _customerController;


        public GetCustomerControllerTests()
        {
            _customerServiceMock = new Mock<ICustomerService>();
            _customerController = new CustomerController(_customerServiceMock.Object);
        }


        [Fact]
        //GIVEN - WHEN - THEN 
        public async Task GetCustomers_ReturnsOk_WhenListHasItems()
        {
            //Arrange
            var customers = new List<CustomerEntity>
            {
                new CustomerEntity {
                    Id = Guid.NewGuid(),
                    Name = "Joao Silva",
                    Email = "joao@email.com",
                    Document = "49524134896",
                    IsActive = true,
                    CreatedDate = DateTime.Now }
            };

            _customerServiceMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == "49524134896")))
                .ReturnsAsync(customers);

            //Act
            var result = await _customerController.GetCustomers(new CustomerFilterRequest { Document = "49524134896" });

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(customers, okResult.Value);
            Assert.Equal(200, okResult.StatusCode);
        }

        // ----------------- Return No Content ------------------

        [Fact]

        public async Task GetCustomers_ReturnsNoContent_WhenListHasItems()
        {
            //Arrange
            var customers = new List<CustomerEntity>();
            

            _customerServiceMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == "00000000000")))
                .ReturnsAsync(customers);

            //Act
            var result = await _customerController.GetCustomers(new CustomerFilterRequest { Document = "00000000000" });

            //Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }
    }
}
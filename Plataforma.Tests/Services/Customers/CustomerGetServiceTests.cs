using Moq;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Services.Customer;

namespace Plataforma.Tests.Services.Customers
{
    public class CustomerGetServiceTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly CustomerService _customerService;

        public CustomerGetServiceTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _customerService = new CustomerService(_customerRepositoryMock.Object);
        }

        [Fact]
        public async Task GetCustomers_ReturnsList_WhenCustomersExist()
        {
            // Arrange
            var filter = new CustomerFilterRequest { Name = "Joao" };
            var customers = new List<CustomerEntity> { new CustomerEntity(), new CustomerEntity() };

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(filter))
                .ReturnsAsync(customers);

            // Act
            var result = await _customerService.GetCustomers(filter);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        // ------------------------------ RETURN EMPTY LIST ------------------------------

        [Fact]
        public async Task GetCustomers_ReturnsEmptyList_WhenNoCustomersFound()
        {
            // Arrange
            var filter = new CustomerFilterRequest { Name = "Inexistente" };

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(filter))
                .ReturnsAsync(new List<CustomerEntity>());

            // Act
            var result = await _customerService.GetCustomers(filter);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

    }
}

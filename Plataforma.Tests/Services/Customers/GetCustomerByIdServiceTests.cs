
using Moq;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Services.Customer;

namespace Plataforma.Tests.Services.Customers
{
    public class GetCustomerByIdServiceTests
    {

        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly CustomerService _customerService;

        public GetCustomerByIdServiceTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _customerService = new CustomerService(_customerRepositoryMock.Object);
        }

        [Fact]
        public async Task GetCustomerById_ReturnsCustomer_WhenCustomerExists()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();
            var customer = new CustomerEntity { Id = Guid.Parse(id) };

            _customerRepositoryMock
                .Setup(x => x.GetCustomerById(id))
                .ReturnsAsync(customer);

            // Act
            var result = await _customerService.GetCustomerById(id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(Guid.Parse(id), result.Id);
        }

        //-------------------------------- RETURN NULL ---------------------------------------

        [Fact]
        public async Task GetCustomerById_ReturnsNull_WhenCustomerNotFound()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();

            _customerRepositoryMock
                .Setup(x => x.GetCustomerById(id))
                .ReturnsAsync((CustomerEntity)null!);

            // Act
            var result = await _customerService.GetCustomerById(id);

            // Assert
            Assert.Null(result);
        }
    }
}

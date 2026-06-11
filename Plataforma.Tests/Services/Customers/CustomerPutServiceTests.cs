using Moq;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Services.Customer;

namespace Plataforma.Tests.Services.Customers
{
    public class CustomerPutServiceTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly CustomerService _customerService;

        public CustomerPutServiceTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _customerService = new CustomerService(_customerRepositoryMock.Object);
        }

        [Fact]
        public async Task PutCustomer_ReturnsError_WhenNameIsEmpty()
        {
            // Arrange
            var request = new CustomerPutRequest { Id = Guid.NewGuid(), Name = "" };

            // Act
            var result = await _customerService.PutCustomer(request);

            // Assert
            Assert.False(result.Success);
            Assert.False(string.IsNullOrWhiteSpace(result.Message));
        }

        [Fact]
        public async Task PutCustomer_ReturnsError_WhenEmailIsInvalid()
        {
            // Arrange
            var request = new CustomerPutRequest
            {
                Id = Guid.NewGuid(),
                Name = "Joao",
                Document = "49524134896",
                Email = "email-invalido",
                IsActive = true
            };

            // Act
            var result = await _customerService.PutCustomer(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Customer_Post_Email_Is_Invalid.GetDescription(), result.Message);
        }

        [Fact]
        public async Task PutCustomer_ReturnsError_WhenDocumentIsInvalid()
        {
            // Arrange
            var request = new CustomerPutRequest
            {
                Id = Guid.NewGuid(),
                Name = "Joao",
                Document = "00000000000",
                Email = "joaolavor.dev@gmail.com",
                IsActive = true
            };

            // Act
            var result = await _customerService.PutCustomer(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Customer_Post_Document_Is_Invalid.GetDescription(), result.Message);
        }

        [Fact]
        public async Task PutCustomer_ReturnsError_WhenCustomerNotFound()
        {
            // Arrange
            var request = new CustomerPutRequest
            {
                Id = Guid.NewGuid(),
                Name = "Joao",
                Document = "49524134896",
                Email = "joaolavor.dev@gmail.com",
                IsActive = true
            };

            _customerRepositoryMock
                .Setup(x => x.GetCustomerById(request.Id.ToString()))
                .ReturnsAsync((CustomerEntity)null!);

            // Act
            var result = await _customerService.PutCustomer(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Customer_Customer_Is_Invalid.GetDescription(), result.Message);
        }

        [Fact]
        public async Task PutCustomer_ReturnsError_WhenDocumentAlreadyExistsForAnotherCustomer()
        {
            // Arrange
            var request = new CustomerPutRequest
            {
                Id = Guid.NewGuid(),
                Name = "Joao",
                Document = "49524134896",
                Email = "joaolavor.dev@gmail.com",
                IsActive = true
            };

            _customerRepositoryMock
                .Setup(x => x.GetCustomerById(request.Id.ToString()))
                .ReturnsAsync(new CustomerEntity { Id = request.Id });

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == request.Document)))
                .ReturnsAsync(new List<CustomerEntity> { new CustomerEntity { Id = Guid.NewGuid() } });

            // Act
            var result = await _customerService.PutCustomer(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Customer_Document_Cannot_Be_Duplicated.GetDescription(), result.Message);
        }

        [Fact]
        public async Task PutCustomer_ReturnsSuccess_WhenCustomerIsUpdated()
        {
            // Arrange
            var request = new CustomerPutRequest
            {
                Id = Guid.NewGuid(),
                Name = "Joao",
                Document = "49524134896",
                Email = "joaolavor.dev@gmail.com",
                IsActive = true
            };

            _customerRepositoryMock
                .Setup(x => x.GetCustomerById(request.Id.ToString()))
                .ReturnsAsync(new CustomerEntity { Id = request.Id });

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == request.Document)))
                .ReturnsAsync(new List<CustomerEntity>());

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Email == request.Email)))
                .ReturnsAsync(new List<CustomerEntity>());

            _customerRepositoryMock
                .Setup(x => x.PutCustomer(It.IsAny<CustomerEntity>()))
                .ReturnsAsync(true);

            // Act
            var result = await _customerService.PutCustomer(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Cliente Atualizado com sucesso!", result.Message);
        }

        [Fact]
        public async Task PutCustomer_ReturnsError_WhenRepositoryFails()
        {
            // Arrange
            var request = new CustomerPutRequest
            {
                Id = Guid.NewGuid(),
                Name = "Joao",
                Document = "49524134896",
                Email = "joaolavor.dev@gmail.com",
                IsActive = true
            };

            _customerRepositoryMock
                .Setup(x => x.GetCustomerById(request.Id.ToString()))
                .ReturnsAsync(new CustomerEntity { Id = request.Id });

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == request.Document)))
                .ReturnsAsync(new List<CustomerEntity>());

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Email == request.Email)))
                .ReturnsAsync(new List<CustomerEntity>());

            _customerRepositoryMock
                .Setup(x => x.PutCustomer(It.IsAny<CustomerEntity>()))
                .ReturnsAsync(false);

            // Act
            var result = await _customerService.PutCustomer(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Customer_Put_cannot_Be_Save.GetDescription(), result.Message);
        }
    }
}
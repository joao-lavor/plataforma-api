using Moq;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Services.Customer;

public class CustomerPutAddressServiceTests
{
    private readonly Mock<ICustomerRepository> _customerRepositoryMock;
    private readonly CustomerService _customerService;

    public CustomerPutAddressServiceTests()
    {
        _customerRepositoryMock = new Mock<ICustomerRepository>();
        _customerService = new CustomerService(_customerRepositoryMock.Object);
    }

    [Fact]
    public async Task PutCustomerAddress_ReturnsError_WhenNumberIsEmpty()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var request = new CustomerPutAddressRequest
        {
            ZipCode = "03965010",
            Number = ""
        };

        // Act
        var result = await _customerService.PutCustomerAddress(id, request);

        // Assert
        Assert.False(result.Success);
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }

    [Fact]
    public async Task PutCustomerAddress_ReturnsError_WhenCustomerNotFound()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var request = new CustomerPutAddressRequest
        {
            ZipCode = "03965010",
            Number = "123",
            Street = "Rua Teste",
            Neighborhood = "Bairro",
            City = "São Paulo",
            State = "SP"
        };

        _customerRepositoryMock
            .Setup(x => x.GetCustomerById(id))
            .ReturnsAsync((CustomerEntity)null!);

        // Act
        var result = await _customerService.PutCustomerAddress(id, request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal(PlataformaErrors.Customer_Customer_Is_Invalid.GetDescription(), result.Message);
    }

    [Fact]
    public async Task PutCustomerAddress_ReturnsSuccess_WhenAddressIsUpdated()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var request = new CustomerPutAddressRequest
        {
            ZipCode = "03965010",
            Number = "123",
            Street = "Rua Teste",
            Neighborhood = "Bairro",
            City = "São Paulo",
            State = "SP"
        };

        _customerRepositoryMock
            .Setup(x => x.GetCustomerById(id))
            .ReturnsAsync(new CustomerEntity { Id = Guid.Parse(id) });

        _customerRepositoryMock
            .Setup(x => x.PutCustomerAddress(It.IsAny<CustomerEntity>()))
            .ReturnsAsync(true);

        // Act
        var result = await _customerService.PutCustomerAddress(id, request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Endereço salvo com sucesso!", result.Message);
    }

    [Fact]
    public async Task PutCustomerAddress_ReturnsError_WhenRepositoryFails()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var request = new CustomerPutAddressRequest
        {
            ZipCode = "03965010",
            Number = "123",
            Street = "Rua Teste",
            Neighborhood = "Bairro",
            City = "São Paulo",
            State = "SP"
        };

        _customerRepositoryMock
            .Setup(x => x.GetCustomerById(id))
            .ReturnsAsync(new CustomerEntity { Id = Guid.Parse(id) });

        _customerRepositoryMock
            .Setup(x => x.PutCustomerAddress(It.IsAny<CustomerEntity>()))
            .ReturnsAsync(false);

        // Act
        var result = await _customerService.PutCustomerAddress(id, request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Falha ao atualizar endereço do cliente", result.Message);
    }
}
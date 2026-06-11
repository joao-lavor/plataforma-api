using Moq;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Services.Customer;

namespace Plataforma.Tests.Services.Customers
{
    public class CustomerDeleteServiceTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly CustomerService _customerService;

        public CustomerDeleteServiceTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _customerService = new CustomerService(_customerRepositoryMock.Object);
        }

        [Fact]

        public async Task DeleteCustomer_ReturnsError_WhenIdEmpty()
        {
            //Arrange 
            var Id = "";

            //Act 
            var result = await _customerService.DeleteCustomer(Id);

            //Assert
            Assert.False(result.Success);
            Assert.Equal("É necessário informar o identificador do cliente", result.Message);
        }


        [Fact]

        public async Task DeleteCustomer_ReturnsError_WhenCustomerNotFound()
        {
            //Arrange 
            var Id = "98345768451";
            _customerRepositoryMock
                   .Setup(x => x.GetCustomerById(Id))
                   .ReturnsAsync((CustomerEntity)null!);

            //Act 
            var result = await _customerService.DeleteCustomer(Id);

            //Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Customer_Customer_Is_Invalid.GetDescription(), result.Message);
        }

        [Fact]

        public async Task DeleteCustomer_ReturnSucess_WhenCustomerIsDeleted()
        {
            var Id = "98345768451";

            _customerRepositoryMock
                .Setup(x => x.GetCustomerById(Id))
                .ReturnsAsync(new CustomerEntity());

            _customerRepositoryMock
                .Setup(x => x.DeleteCustomer(Id))
                .ReturnsAsync(true);

            //Act 
            var result = await _customerService.DeleteCustomer(Id);

            //Assert
            Assert.True(result.Success);
            Assert.Equal("Cliente excluído com sucesso!", result.Message);
        }

        [Fact]

        public async Task DeleteCustomer_ReturnsError_WhenDeleteFails()
        {
            var Id = "98345768451";

            _customerRepositoryMock
                .Setup(x => x.GetCustomerById(Id))
                .ReturnsAsync(new CustomerEntity());

            _customerRepositoryMock
                .Setup(x => x.DeleteCustomer(Id))
                .ReturnsAsync(false);

            //Act 
            var result = await _customerService.DeleteCustomer(Id);

            //Assert
            Assert.False(result.Success);
            Assert.Equal("Falha ao excluir cliente", result.Message);
        }
    }
}

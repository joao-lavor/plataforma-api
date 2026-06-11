using Moq;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Services.Customer;

namespace Plataforma.Tests.Services.Customers
{
    public class CustomerPostServiceTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly CustomerService _customerService;

        public CustomerPostServiceTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _customerService = new CustomerService(_customerRepositoryMock.Object);
        }

        [Fact]

        public async Task PostCustomer_SuccessError()
        {
            //Arrange
            var request = new CustomerPostRequest
            {
                Name = ""
            };

            //Act
            var result = await _customerService.PostCustomer(request);

            //Assert
            Assert.False(result.Success);
            Assert.False(string.IsNullOrWhiteSpace(result.Message));
        }

        [Fact]

        public async Task PostCustomer_SuccessError_EmailIsInvalid()
        {
            //Arrange
            var request = new CustomerPostRequest
            {
                Name = "Joao",
                Email = "",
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

            //Act
            var result = await _customerService.PostCustomer(request);

            //Assert
            Assert.False(result.Success);
            Assert.Equal(result.Message, PlataformaErrors.Customer_Post_Email_Cannot_Be_Null_Or_Empty.GetDescription());
        }

        [Fact]

        public async Task PostCustomer_SuccessError_NameIsInvalid()
        {
            //Arrange
            var request = new CustomerPostRequest
            {
                Name = "",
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

            //Act
            var result = await _customerService.PostCustomer(request);

            //Assert
            Assert.False(result.Success);
            Assert.Equal(result.Message, PlataformaErrors.Customer_Post_Name_Cannot_Be_Null_Or_Empty.GetDescription());

        }

        [Fact]

        public async Task PostCustomer_SuccessError_DocumentAlreadyExists()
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

            var ListEntity = new List<CustomerEntity>
                {
                    new CustomerEntity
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
                } };

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == request.Document)))
                .ReturnsAsync(ListEntity);

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Email == request.Email)))
                .ReturnsAsync(new List<CustomerEntity>());

            //Act
            var result = await _customerService.PostCustomer(request);

            //Assert
            Assert.False(result.Success);
            Assert.Equal(result.Message, PlataformaErrors.Customer_Document_Cannot_Be_Duplicated.GetDescription());

        }

        [Fact]

        public async Task PostCustomer_SuccessError_EmailAlreadyExists()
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

            var ListEntity = new List<CustomerEntity>
                {
                    new CustomerEntity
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
                } };

            _customerRepositoryMock
               .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Email == request.Email)))
               .ReturnsAsync(ListEntity);

            _customerRepositoryMock
                 .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == request.Document)))
                 .ReturnsAsync(new List<CustomerEntity>());

           

            //Act
            var result = await _customerService.PostCustomer(request);

            //Assert
            Assert.False(result.Success);
            Assert.Equal(result.Message, PlataformaErrors.Customer_Email_Cannot_Be_Duplicated.GetDescription());

        }

        [Fact]

        public async Task PostCustomer_ReturnSuccessError_WhenDocumentIsInvalid()
        {
            //Arrange
            var request = new CustomerPostRequest
            {
                Name = "Joao",
                Email = "joaolavor.dev@gmail.com",
                BirthDate = DateTime.Now,
                City = "SP",
                Complement = "",
                Document = "00000000000",
                IsActive = true,
                Neighborhood = "São Mateus",
                Number = "451",
                State = "SP",
                Street = "Rua Dr raul manso sayão filho",
                ZipCode = "03965010"
            };

            //Act
            var result = await _customerService.PostCustomer(request);

            //Assert
            Assert.False(result.Success);
            Assert.Equal(result.Message, PlataformaErrors.Customer_Post_Document_Is_Invalid.GetDescription());

        }

        [Fact]
        public async Task PostCustomer_ReturnsSuccess_WhenCustomerIsCreated()
        {
            // Arrange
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

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == request.Document)))
                .ReturnsAsync(new List<CustomerEntity>());

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Email == request.Email)))
                .ReturnsAsync(new List<CustomerEntity>());

            _customerRepositoryMock
                .Setup(x => x.PostCustomer(It.IsAny<CustomerEntity>()))
                .ReturnsAsync(true);

            // Act
            var result = await _customerService.PostCustomer(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Cliente Cadastrado com sucesso!", result.Message);
        }

        [Fact]
        public async Task PostCustomer_ReturnsSuccessError_WhenCustomerNotIsCreated()
        {
            // Arrange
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

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Document == request.Document)))
                .ReturnsAsync(new List<CustomerEntity>());

            _customerRepositoryMock
                .Setup(x => x.GetCustomers(It.Is<CustomerFilterRequest>(f => f.Email == request.Email)))
                .ReturnsAsync(new List<CustomerEntity>());

            _customerRepositoryMock
                .Setup(x => x.PostCustomer(It.IsAny<CustomerEntity>()))
                .ReturnsAsync(false);

            // Act
            var result = await _customerService.PostCustomer(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Customer_Post_cannot_Be_Save.GetDescription(), result.Message);
        }



    }


}

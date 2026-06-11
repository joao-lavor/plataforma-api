using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO.Address;
using Plataforma.Core.Interfaces.ExternalApi;

namespace Plataforma.Tests.Controllers.Address
{
    public class GetAddressByCepControllerTests
    {
        private readonly Mock<IBrasilApiService> _brasilApiServiceMock;
        private readonly AddressController _addressController;

        public GetAddressByCepControllerTests()
        {
            _brasilApiServiceMock = new Mock<IBrasilApiService>();
            _addressController = new AddressController(_brasilApiServiceMock.Object);
        }

        [Fact]
        public async Task GetAddressByCep_ReturnsOk_WhenCepIsFound()
        {
            // Arrange
            var cep = "03965010";
            var address = new AddressResponse
            {
                Zipcode = cep,
                Street = "Rua Teste",
                Neighborhood = "São Mateus",
                City = "São Paulo",
                State = "SP"
            };

            _brasilApiServiceMock
                .Setup(x => x.GetAddressByCep(cep))
                .ReturnsAsync(address);

            // Act
            var result = await _addressController.GetAddressByCep(cep);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(address, okResult.Value);
        }

        //------------------------------ RETURN NOTFOUND -----------------------------------


        [Fact]
        public async Task GetAddressByCep_ReturnsNotFound_WhenCepDoesNotExist()
        {
            // Arrange
            var cep = "00000000";

            _brasilApiServiceMock
                .Setup(x => x.GetAddressByCep(cep))
                .ReturnsAsync((AddressResponse)null!);

            // Act
            var result = await _addressController.GetAddressByCep(cep);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

    }
}

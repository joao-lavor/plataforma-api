using Microsoft.Extensions.Logging;
using Moq;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Services.Product;

namespace Plataforma.Tests.Services.Product
{
    public class GetProductByIdServiceTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly Mock<ILogger<ProductService>> _loggerMock;
        private readonly ProductService _productService;

        public GetProductByIdServiceTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _loggerMock = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(_productRepositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetProductById_ReturnsProduct_WhenProductExists()
        {
            // Arrange
            var id = Guid.NewGuid();
            var product = new ProductEntity { Id = id };

            _productRepositoryMock
                .Setup(x => x.GetProductById(id))
                .ReturnsAsync(product);

            // Act
            var result = await _productService.GetProductById(id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
        }
    }
}

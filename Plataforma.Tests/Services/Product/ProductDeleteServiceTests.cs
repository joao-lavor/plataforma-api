using Microsoft.Extensions.Logging;
using Moq;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Services.Product;

namespace Plataforma.Tests.Services.Product
{
    public class ProductDeleteServiceTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly Mock<ILogger<ProductService>> _loggerMock;
        private readonly ProductService _productService;

        public ProductDeleteServiceTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _loggerMock = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(_productRepositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task DeleteProduct_ReturnsError_WhenProductNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            _productRepositoryMock
                .Setup(x => x.GetProductById(id))
                .ReturnsAsync((ProductEntity)null!);

            // Act
            var result = await _productService.DeleteProduct(id);

            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public async Task DeleteProduct_ReturnsSuccess_WhenProductIsDeleted()
        {
            // Arrange
            var id = Guid.NewGuid();

            _productRepositoryMock
                .Setup(x => x.GetProductById(id))
                .ReturnsAsync(new ProductEntity { Id = id });

            _productRepositoryMock
                .Setup(x => x.DeleteProduct(id))
                .ReturnsAsync(true);

            // Act
            var result = await _productService.DeleteProduct(id);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Produto excluído com sucesso!", result.Message);
        }

        [Fact]
        public async Task DeleteProduct_ReturnsError_WhenDeleteFails()
        {
            // Arrange
            var id = Guid.NewGuid();

            _productRepositoryMock
                .Setup(x => x.GetProductById(id))
                .ReturnsAsync(new ProductEntity { Id = id });

            _productRepositoryMock
                .Setup(x => x.DeleteProduct(id))
                .ReturnsAsync(false);

            // Act
            var result = await _productService.DeleteProduct(id);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Falha ao excluir produto", result.Message);
        }

    }
}

using Microsoft.Extensions.Logging;
using Moq;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Services.Product;


namespace Plataforma.Tests.Services.Product
{
    public class ProductPutServiceTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly Mock<ILogger<ProductService>> _loggerMock;
        private readonly ProductService _productService;

        public ProductPutServiceTests()
        {

            _productRepositoryMock = new Mock<IProductRepository>();
            _loggerMock = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(_productRepositoryMock.Object, _loggerMock.Object);
        }


        [Fact]
        public async Task PutProduct_ReturnsError_WhenDescriptionIsEmpty()
        {
            // Arrange
            var request = new ProductPutRequest { Id = Guid.NewGuid(), Description = "", ProductCode = "P001", Price = 10 };

            // Act
            var result = await _productService.PutProduct(request);

            // Assert
            Assert.False(result.Success);
            Assert.False(string.IsNullOrWhiteSpace(result.Message));
        }

        [Fact]
        public async Task PutProduct_ReturnsError_WhenProductNotFound()
        {
            // Arrange
            var request = new ProductPutRequest { Id = Guid.NewGuid(), Description = "Produto", ProductCode = "P001", Price = 10 };

            _productRepositoryMock
                .Setup(x => x.GetProductById(request.Id))
                .ReturnsAsync((ProductEntity)null!);

            // Act
            var result = await _productService.PutProduct(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Product_ProductId_is_Invalid.GetDescription(), result.Message);
        }

        [Fact]
        public async Task PutProduct_ReturnsSuccess_WhenProductIsUpdated()
        {
            // Arrange
            var request = new ProductPutRequest { Id = Guid.NewGuid(), Description = "Produto", ProductCode = "P001", Price = 10, IsActive = true };

            _productRepositoryMock
                .Setup(x => x.GetProductById(request.Id))
                .ReturnsAsync(new ProductEntity { Id = request.Id });

            _productRepositoryMock
                .Setup(x => x.GetProducts(It.Is<ProductFilterRequest>(f => f.ProductCode == request.ProductCode)))
                .ReturnsAsync(new List<ProductEntity>());

            _productRepositoryMock
                .Setup(x => x.PutProduct(It.IsAny<ProductEntity>()))
                .ReturnsAsync(true);

            // Act
            var result = await _productService.PutProduct(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Produto Atualizado com sucesso!", result.Message);
        }
    }
}

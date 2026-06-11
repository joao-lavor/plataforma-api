using Microsoft.Extensions.Logging;
using Moq;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Services.Product;

namespace Plataforma.Tests.Services.Products
{
    public class ProductPostServiceTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly Mock<ILogger<ProductService>> _loggerMock;
        private readonly ProductService _productService;

        public ProductPostServiceTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _loggerMock = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(_productRepositoryMock.Object, _loggerMock.Object);
        }


        [Fact]
        public async Task PostProduct_ReturnsError_WhenDescriptionIsEmpty()
        {
            // Arrange
            var request = new ProductPostRequest { Description = "", ProductCode = "1", Price = 10 };

            // Act
            var result = await _productService.PostProduct(request);

            // Assert
            Assert.False(result.Success);
            Assert.False(string.IsNullOrWhiteSpace(result.Message));
        }

        //---------------------------------------- RETURN ERROR WHEN PRODUCT CODE ALREADY EXISTS -------------------------------------
        [Fact]
        public async Task PostProduct_ReturnsError_WhenProductCodeAlreadyExists()
        {
            // Arrange
            var request = new ProductPostRequest { Description = "Produto", ProductCode = "1", Price = 10, IsActive = true };

            _productRepositoryMock
                .Setup(x => x.GetProducts(It.Is<ProductFilterRequest>(f => f.ProductCode == request.ProductCode)))
                .ReturnsAsync(new List<ProductEntity> { new ProductEntity() });

            // Act
            var result = await _productService.PostProduct(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PlataformaErrors.Product_Code_Cannot_Be_Duplicated.GetDescription(), result.Message);
        }

        //--------------------------------------- RETURN SUCCESS ----------------------------------------------

        [Fact]
        public async Task PostProduct_ReturnsSuccess_WhenProductIsCreated()
        {
            // Arrange
            var request = new ProductPostRequest { Description = "Produto", ProductCode = "1", Price = 10, IsActive = true };

            _productRepositoryMock
                .Setup(x => x.GetProducts(It.Is<ProductFilterRequest>(f => f.ProductCode == request.ProductCode)))
                .ReturnsAsync(new List<ProductEntity>());

            _productRepositoryMock
                .Setup(x => x.PostProduct(It.IsAny<ProductEntity>()))
                .ReturnsAsync(true);

            // Act
            var result = await _productService.PostProduct(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Produto Cadastrado com sucesso!", result.Message);
        }

        //---------------------------- RETURN REPOSITORY FAILS ------------------------------

        [Fact]
        public async Task PostProduct_ReturnsError_WhenRepositoryFails()
        {
            // Arrange
            var request = new ProductPostRequest { Description = "Produto", ProductCode = "1", Price = 10, IsActive = true };

            _productRepositoryMock
                .Setup(x => x.GetProducts(It.Is<ProductFilterRequest>(f => f.ProductCode == request.ProductCode)))
                .ReturnsAsync(new List<ProductEntity>());

            _productRepositoryMock
                .Setup(x => x.PostProduct(It.IsAny<ProductEntity>()))
                .ReturnsAsync(false);

            // Act
            var result = await _productService.PostProduct(request);

            // Assert
            Assert.False(result.Success);
        }
    }
}
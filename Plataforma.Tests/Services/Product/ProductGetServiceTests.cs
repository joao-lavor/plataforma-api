using Microsoft.Extensions.Logging;
using Moq;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Services.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plataforma.Tests.Services.Product
{
    public class ProductGetServiceTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly Mock<ILogger<ProductService>> _loggerMock;
        private readonly ProductService _productService;

        public ProductGetServiceTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _loggerMock = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(_productRepositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetProducts_ReturnsList_WhenProductsExist()
        {
            // Arrange
            var filter = new ProductFilterRequest { Description = "Produto" };
            var products = new List<ProductEntity> { new ProductEntity(), new ProductEntity() };

            _productRepositoryMock
                .Setup(x => x.GetProducts(filter))
                .ReturnsAsync(products);

            // Act
            var result = await _productService.GetProducts(filter);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Interfaces.Product;
using System.Runtime.CompilerServices;

namespace Plataforma.Tests.Controllers.Products
{
    public class GetProductControllerTests
    {
        private readonly Mock<IProductService> _productServiceMock;
        private readonly ProductController _productController;
        public GetProductControllerTests()
        {
            _productServiceMock = new Mock<IProductService>();
            _productController = new ProductController(_productServiceMock.Object);
        }

        [Fact]

        public async Task GetProduct_ReturnsOk_WhenProductIsExist()
        {
            //Arrange
            var products = new List<ProductEntity> { new ProductEntity() };
            var filter = new ProductFilterRequest
            {
                Description = "product",
                ProductCode = "1"
            };

            _productServiceMock
                .Setup(x => x.GetProducts(filter))
                .ReturnsAsync(products);

            //Act
            var result = await _productController.GetProducts(filter);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(products, okResult.Value);
        }

        //--------------------------- RETURN NO CONTENT ------------------------
        [Fact]

        public async Task GetProduct_ReturnsNoContent_WhenProductIsNotFound()
        {
            //Arrange
            var products = new List<ProductEntity>();
            var filter = new ProductFilterRequest
            {
                Description = "product",
                ProductCode = "1"
            };

            _productServiceMock
                .Setup(x => x.GetProducts(filter))
                .ReturnsAsync(products);

            //Act
            var result = await _productController.GetProducts(filter);

            //Assert
            var NoContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, NoContentResult.StatusCode);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Interfaces.Product;

namespace Plataforma.Tests.Controllers.Products
{
    public class GetProductByIdControllerTests
    {
        private readonly Mock<IProductService> _productServiceMock;
        private readonly ProductController _productController;
        public GetProductByIdControllerTests()
        {
            _productServiceMock = new Mock<IProductService>();
            _productController = new ProductController(_productServiceMock.Object);
        }

        [Fact]
        public async Task GetProductById_ReturnsOK_WhenProductExists()
        {
            //Arrange
            var productId = Guid.NewGuid();
            var product = new ProductEntity();

            _productServiceMock
                .Setup(x => x.GetProductById(productId))
                .ReturnsAsync(product);

            //Act
            var result = await _productController.GetProductById(productId);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(product, okResult.Value);
        }

        //---------------------------------- RETURN NO CONTENT -------------------------

        [Fact]
        public async Task GetProductById_ReturnsNoContent_WhenProductIsNotFound()
        {
            //Arrange
            var productId = Guid.NewGuid();

            _productServiceMock
                .Setup(x => x.GetProductById(productId))
                .ReturnsAsync((ProductEntity)null!);

            //Act
            var result = await _productController.GetProductById(productId);

            //Assert
            var NoContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, NoContentResult.StatusCode);
        }
    }
}

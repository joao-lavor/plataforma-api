using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.Interfaces.Product;

namespace Plataforma.Tests.Controllers.Products
{
    public class DeleteProductControllerTests
    {
        private readonly Mock<IProductService> _productServiceMock;
        private readonly ProductController _productController;

        public DeleteProductControllerTests()
        {
            _productServiceMock = new Mock<IProductService>();
            _productController = new ProductController(_productServiceMock.Object);
        }

        [Fact]
        public async Task DeleteProduct_ReturnsOk_WhenProductExists()
        {
            //Arrange
            var productId = Guid.NewGuid();

            _productServiceMock
                .Setup(x => x.DeleteProduct(productId))
                .ReturnsAsync(new DeafultMessage(productId.ToString(), "Produto excluido com sucesso!", true));

            //Act
            var result = await _productController.DeleteProduct(productId);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<DeafultMessage>(okResult.Value);
            Assert.Equal(productId.ToString(), value.Id);
            Assert.Equal("Produto excluido com sucesso!", value.Message);
            Assert.True(value.Success);

        }

        //-------------------------------- RETURNS BADREQUEST ----------------------------------------

        [Fact]
        public async Task DeleteProduct_ReturnsBadRequest_WhenProductDoesNotExist()
        {
            //Arrange
            var productId = Guid.NewGuid();

            _productServiceMock
                .Setup(x => x.DeleteProduct(productId))
                .ReturnsAsync(new DeafultMessage(productId.ToString(), "Falha ao excluir product!", false));

            //Act
            var result = await _productController.DeleteProduct(productId);

            //Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Falha ao excluir product!", badResult.Value);
            Assert.Equal(400, badResult.StatusCode);

        }
    }
}

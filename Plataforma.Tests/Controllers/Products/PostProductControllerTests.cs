using Microsoft.AspNetCore.Mvc;
using Moq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Interfaces.Product;

namespace Plataforma.Tests.Controllers.Products
{
    public class PostProductControllerTests
    {
        private readonly Mock<IProductService> _productServiceMock;
        private readonly ProductController _productController;

        public PostProductControllerTests()
        {
            _productServiceMock = new Mock<IProductService>();
            _productController = new ProductController(_productServiceMock.Object);
        }

        [Fact]
        public async Task PostProduct_ReturnsOk_WhenProductIsCreated()
        {
            var request = new ProductPostRequest
            {
                Description = "teste",
                Price = 10,
                IsActive = true,
                ProductCode = "1"
            };

            var serviceResult = new DeafultMessage(Guid.NewGuid().ToString(), "Product Cadastrado com Sucesso!", true);

            _productServiceMock
                    .Setup(x => x.PostProduct(request))
                    .ReturnsAsync(serviceResult);

            //Act
            var result = await _productController.PostProduct(request);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(serviceResult, okResult.Value);
        }

        //---------------------- RETURN BADREQUEST ------------------------------

        [Fact]

        public async Task PostProduct_ReturnsBadRequest_WhenProductIsInvalid()
        {
            var request = new ProductPostRequest
            {
                Description = "badRequest",
                Price = 10,
                IsActive = true,
                ProductCode = "1"
            };

            var serviceResult = new DeafultMessage(Guid.NewGuid().ToString(), "Falha ao cadastrar produto!", false);

            _productServiceMock
                    .Setup(x => x.PostProduct(request))
                    .ReturnsAsync(serviceResult);

            //Act
            var result = await _productController.PostProduct(request);

            //Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(serviceResult.Message, badResult.Value);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Newtonsoft.Json.Linq;
using Plataforma.Api.Controllers;
using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Interfaces.Product;

namespace Plataforma.Tests.Controllers.Products
{
    public class PutProductControllerTests
    {
        private readonly Mock<IProductService> _productServiceMock;
        private readonly ProductController _productController;

        public PutProductControllerTests()
        {
            _productServiceMock = new Mock<IProductService>();
            _productController = new ProductController(_productServiceMock.Object);
        }

        [Fact]

        public async Task PutProduct_ReturnsOk_WhenProductIsValid()
        {
            //Arrange
            var product = new ProductPutRequest
            {
                Id = Guid.NewGuid(),
                Description = "teste",
                Price = 10,
                IsActive = true,
                ProductCode = "1"
            };
            var serviceResult = new DeafultMessage(product.Id.ToString(),"Produto atualizado com sucesso!",true);
            _productServiceMock
                .Setup(x => x.PutProduct(product))
                .ReturnsAsync(serviceResult);

            //Act
            var result = await _productController.PutProduct(product);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(serviceResult, okResult.Value);
            
        }

        //----------------------- RETURN BADREQUEST --------------------------

        [Fact]

        public async Task PutProduct_ReturnsBadRequest_WhenProductIsInvalid()
        {
            //Arrange
            var product = new ProductPutRequest
            {
                Id = Guid.NewGuid(),
                Description = "teste",
                Price = 10,
                IsActive = true,
                ProductCode = "1"
            };
            var serviceResult = new DeafultMessage(product.Id.ToString(), PlataformaErrors.Customer_Put_cannot_Be_Save.GetDescription(), false);
            _productServiceMock
                .Setup(x => x.PutProduct(product))
                .ReturnsAsync(serviceResult);

            //Act
            var result = await _productController.PutProduct(product);

            //Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(PlataformaErrors.Customer_Put_cannot_Be_Save.GetDescription(), badRequestResult.Value);
        }

    }
}

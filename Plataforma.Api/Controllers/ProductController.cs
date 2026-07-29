
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Interfaces.Product;

namespace Plataforma.Api.Controllers
{
    [Authorize]
    [Route("v1/[Controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetProductById([FromRoute] Guid id)
        {
            var _result = await _service.GetProductById(id);

            if (_result == null)
                return NoContent();

            return Ok(_result);
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetProducts([FromQuery] ProductFilterRequest filter)
        {
            var _result = await _service.GetProducts(filter);

            if (_result.Count == 0)
                return NoContent();

            return Ok(_result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> PostProduct([FromBody] ProductPostRequest customer)
        {
            var _result = await _service.PostProduct(customer);

            if (!_result.Success)
                return BadRequest(_result.Message);

            return Ok(_result);
        }

        [HttpPut("update")]
        public async Task<IActionResult> PutProduct([FromBody] ProductPutRequest customer)
        {
            var _result = await _service.PutProduct(customer);

            if (!_result.Success)
                return BadRequest(_result.Message);

            return Ok(_result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] Guid id)
        {
            var _result = await _service.DeleteProduct(id);

            if (!_result.Success)
                return BadRequest(_result.Message);

            return Ok(_result);
        }

    }
}

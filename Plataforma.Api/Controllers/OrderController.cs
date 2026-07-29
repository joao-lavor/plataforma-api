using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Interfaces.Order;

namespace Plataforma.Api.Controllers
{
    [Authorize]
    [Route("v1/[Controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        public OrderController(IOrderService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> PostOrder([FromBody] OrderPostRequest order)
        {
            
            var _result = await _service.PostOrder(order);

            if (!_result.Success)
                return BadRequest(_result.Message);
            
            return Ok(_result);
        }


        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders([FromQuery] OrderFilterRequest filter)
        {

            var _result = await _service.GetOrders(filter);

            if (_result.Count==0)
                return NoContent();

            return Ok(_result);
        }

        [HttpPut("add-item")]
        public async Task<IActionResult> PostOrderItem([FromBody] OrderItemPostRequest orderItem)
        {
            
            var _result = await _service.PostOrderItem(orderItem);

            if (!_result.Success)
                return BadRequest(_result.Message);
            
            return Ok(_result);
        }


        [HttpPut("close/{orderId}")]
        public async Task<IActionResult> CloseOrder([FromRoute] Guid orderId)
        {

            var _result = await _service.PutCloseOrder(orderId);

            if (!_result.Success)
                return BadRequest(_result.Message);
            
            return Ok(_result);
        }

        [HttpPut("cancel/{orderId}")]
        public async Task<IActionResult> CancelOrder([FromRoute] Guid orderId)
        {
            
            var _result = await _service.PutCancelOrder(orderId);

            if (!_result.Success)
                return BadRequest(_result.Message);
            
            return Ok(_result);
        }

    }
}

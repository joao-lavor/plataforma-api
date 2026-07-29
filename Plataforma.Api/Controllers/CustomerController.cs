
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Interfaces.Customer;

namespace Plataforma.Api.Controllers
{
    [Authorize]
    [Route("v1/[Controller]")]
    [ApiController]

    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
      
        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetCustomerById([FromRoute] string id)
        {
            var _result = await _customerService.GetCustomerById(id);

            if (_result == null)
                return NoContent();

            return Ok(_result);
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetCustomers([FromQuery] CustomerFilterRequest filter)
        {
            var _result = await _customerService.GetCustomers(filter);

            if (_result.Count == 0)
                return NoContent();

            return Ok(_result);
        }
        
        [HttpPost("create")]
        public async Task<IActionResult> PostCustomer([FromBody] CustomerPostRequest customer)
        {
            var _result = await _customerService.PostCustomer(customer);

            if (!_result.Success)
                return BadRequest(_result.Message);

            return Ok(_result);
        }

        [HttpPut("update")]
        public async Task<IActionResult> PutCustomer([FromBody] CustomerPutRequest customer)
        {
            var _result = await _customerService.PutCustomer(customer);

            if (!_result.Success)
                return BadRequest(_result.Message);

            return Ok(_result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer([FromRoute] string id)
        {
            var _result = await _customerService.DeleteCustomer(id);

            if (!_result.Success)
                return BadRequest(_result.Message);

            return Ok(_result);
        }

        [HttpPut("{id}/address")]

        public async Task<IActionResult> PutCustomerAddress([FromRoute] string id,[FromBody] CustomerPutAddressRequest request)
        {
            var _result = await _customerService.PutCustomerAddress(id, request);

            if (!_result.Success)
                return BadRequest(_result.Message);

            return Ok(_result);
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plataforma.Core.DTO.Erros;
using Plataforma.Core.Exceptions;
using Plataforma.Core.Interfaces.ExternalApi;

namespace Plataforma.Api.Controllers
{
    [Authorize]
    [Route("zipcode")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IBrasilApiService _brasilApiService;

        public AddressController(IBrasilApiService brasilApiService)
        {
            _brasilApiService = brasilApiService;
        }

        [HttpGet("{cep}")] 
        public async Task<IActionResult> GetAddressByCep([FromRoute] string cep)
        {
           var result = await _brasilApiService.GetAddressByCep(cep);

            if (result == null)
                return NotFound(new { message = "CEP não encontrado" });
            
            return Ok(result);
        }
    }
}

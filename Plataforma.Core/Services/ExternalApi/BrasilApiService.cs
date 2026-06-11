using Plataforma.Core.DTO.Address;
using Plataforma.Core.Exceptions;
using Plataforma.Core.Interfaces.ExternalApi;
using Plataforma.Core.Validators.ExternalApi;
using System.Net;
using System.Text.Json;

namespace Plataforma.Core.Services.ExternalApi
{
    public class BrasilApiService : IBrasilApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BrasilApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<AddressResponse> GetAddressByCep(string cep)
        {
            var validator = new CepRequestValidation();
            var result = validator.Validate(cep);

            if (!result.IsValid)
                throw new CepValidationException(result.Errors.First().ErrorMessage);

            var client = _httpClientFactory.CreateClient("BrasilApi");

            var response = await client.GetAsync($"api/cep/v2/{cep}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new CepNotFoundException("CEP não encontrado");

            if (!response.IsSuccessStatusCode)
                throw new ExternalApiException("Erro interno no serviço de CEP");

            var json = await response.Content.ReadAsStringAsync();

            var brasilApiResponse = JsonSerializer.Deserialize<BrasilApiResponse>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            return new AddressResponse
            {
                Zipcode = brasilApiResponse.Cep,
                Street = brasilApiResponse.Street,
                Neighborhood = brasilApiResponse.Neighborhood,
                City = brasilApiResponse.City,
                State = brasilApiResponse.State
            };
        }
    }
}
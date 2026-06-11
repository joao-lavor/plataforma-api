using Plataforma.Core.Infra.Data.Interfaces.ApiClient;
using Plataforma.Core.Interfaces.ApiClient;

namespace Plataforma.Core.Services.ApiClient
{
    public class ApiClientService : IApiClientService
    {
        private readonly IApiClientRepository _repository;

        public ApiClientService(IApiClientRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> ValidateCredentialsAsync(string client, string secret)
        {
            var apiClient = await _repository.GetByCredentialsAsync(client, secret);
            return apiClient is not null;
        }
    }
}
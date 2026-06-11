
using Plataforma.Core.Infra.Data.Entities;

namespace Plataforma.Core.Infra.Data.Interfaces.ApiClient
{
    public interface IApiClientRepository
    {
        Task<ApiClientEntity?> GetByCredentialsAsync(string client, string secret);
    }
}

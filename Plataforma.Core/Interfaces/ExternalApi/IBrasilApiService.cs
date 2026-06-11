using Plataforma.Core.DTO.Address;

namespace Plataforma.Core.Interfaces.ExternalApi
{
    public interface IBrasilApiService
    {
        Task<AddressResponse?> GetAddressByCep(string cep);
    }
}

namespace Plataforma.Core.Interfaces.ApiClient
{
    public interface IApiClientService
    {
        Task<bool> ValidateCredentialsAsync(string client, string secret);
    }
}
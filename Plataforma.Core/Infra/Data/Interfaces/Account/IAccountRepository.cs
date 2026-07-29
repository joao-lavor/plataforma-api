namespace Plataforma.Core.Infra.Data.Interfaces.Account
{
    public interface IAccountRepository 
    {
        Task<bool> IsAccountActiveAsync(Guid userId);
    }
}

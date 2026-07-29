using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Account;
using Plataforma.Core.Infra.Interfaces;

namespace Plataforma.Core.Infra.Data.Repositories.Account
{
    public class AccountRepository : IAccountRepository
    {
        private readonly IMySqlDbConnection _connection;
        private string _table = "accounts";
        public AccountRepository(IMySqlDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<bool> IsAccountActiveAsync (Guid userId)
        {
            var _sqlQuery = @$"select isActive from {_table} where id = @id";
            var _param = new { id = userId };
           
            var result = await _connection.QueryFirstOrDefaultAsync<bool>(_sqlQuery, _param);
            return result;  
        }
    }
}

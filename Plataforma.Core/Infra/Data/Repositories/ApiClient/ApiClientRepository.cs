using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.ApiClient;
using Plataforma.Core.Infra.Interfaces;

namespace Plataforma.Core.Infra.Data.Repositories.ApiClient
{
    public class ApiClientRepository : IApiClientRepository
    {
        private readonly IMySqlDbConnection _connection;
        private string _table = "api_clients";

        public ApiClientRepository(IMySqlDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<ApiClientEntity?> GetByCredentialsAsync(string client, string secret) 
        {
            var _sqlQuery = $@"SELECT * FROM {_table}
                               WHERE client = @client
                               AND secret = @secret
                               AND active = TRUE";

            var _param = new { client, secret };

            return await _connection.QueryFirstOrDefaultAsync<ApiClientEntity>(_sqlQuery, _param); 
        }
    }
}
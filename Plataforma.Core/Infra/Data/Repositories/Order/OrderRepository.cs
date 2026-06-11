using Dapper;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Enums;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Order;
using Plataforma.Core.Infra.Interfaces;

namespace Plataforma.Core.Infra.Data.Repositories.Order
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IMySqlDbConnection _connection;
        private string _table = "orders";
        public OrderRepository(IMySqlDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<OrderEntity> GetOrderById(string id)
        {
            var _sqlQuery = @$"select * from {_table} where id = @id";
            var _param = new { id };
            var _result = await _connection.QueryFirstOrDefaultAsync<OrderEntity>(_sqlQuery, _param);
            return _result;
        }

        public async Task<bool> PostOrder(OrderEntity product)
        {
            var _sqlQuery = @$"insert into {_table} (id, document, total, status)
                               values(@id, @document, @total, @status)";
            var _param = new
            {
                id = product.Id,
                document = product.Document,
                total = product.Total,
                status = product.Status,
            };
            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }

        public async Task<bool> PutStatusOrder(Guid orderId, OrderEnum statusId)
        {
            var _sqlQuery = @$"update {_table} set status = @status where id = @id";
            var _param = new
            {
                id = orderId,
                status = statusId
            };
            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }
        public async Task<List<OrderEntity>> GetOrders(OrderFilterRequest filter)
        {
            var _sqlQuery = @$"select * from {_table} WHERE 1=1";
            var parameters = new DynamicParameters();

            if (filter.Document != null)
            {
                _sqlQuery += " AND document = @document";
                parameters.Add("document", filter.Document);
            }

            if (filter.Id != null)
            {
                _sqlQuery += " AND id = @id";
                parameters.Add("id", filter.Id);
            }

            var _result = await _connection.QueryAsync<OrderEntity>(_sqlQuery, parameters);
            return _result.ToList();
        }

        public async Task<bool> DeleteOrder(Guid orderId)
        {
            var _sqlQuery = @$"delete from {_table} where id = @id";
            var _param = new
            {
                orderId
            };
            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;

        }

    }
}

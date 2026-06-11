using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Order;
using Plataforma.Core.Infra.Interfaces;


namespace Plataforma.Core.Infra.Data.Repositories.Order
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly IMySqlDbConnection _connection;
        private string _table = "orderItems";
        public OrderItemRepository(IMySqlDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<OrderItemEntity> GetOrderItemById(string id)
        {
            var _sqlQuery = @$"select * from {_table} where id = @id";
            var _param = new { id };
            var _result = await _connection.QueryFirstOrDefaultAsync<OrderItemEntity>(_sqlQuery, _param);
            return _result;
        }

        public async Task<bool> PostOrderItem(OrderItemEntity orderItem)
        {
            var _sqlQuery = @$"insert into {_table}(id, orderId, productId, price, description, quantity, total)
                               values(@id, @orderId, @productId, @price, @description, @quantity, @total)";
            var _param = new
            {
                id = orderItem.Id,
                orderId = orderItem.OrderId,
                productId = orderItem.ProductId,
                price = orderItem.Price,
                description = orderItem.Description,
                quantity = orderItem.Quantity,
                total = orderItem.Total,
            };
            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }


        public async Task<List<OrderItemEntity>> GetOrderItems(Guid orderId)
        {
            var _sqlQuery = @$"select * from {_table} WHERE orderId = @orderId";
            var parameters = new { orderId };
            var _result = await _connection.QueryAsync<OrderItemEntity>(_sqlQuery, parameters);
            return _result.ToList();
        }

        public async Task<bool> DeleteOrderItem(Guid id)
        {
            var _sqlQuery = @$"delete from {_table} WHERE id = @id";
            var parameters = new { id };
            var _result = await _connection.ExecuteAsync(_sqlQuery, parameters);
            return _result > 0;
        }

    }
}

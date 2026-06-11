using Plataforma.Core.DTO.Order;
using Plataforma.Core.Enums;
using Plataforma.Core.Infra.Data.Entities;

namespace Plataforma.Core.Infra.Data.Interfaces.Order
{
    public interface IOrderRepository
    {
        Task<OrderEntity> GetOrderById(string id);
        Task<bool> PostOrder(OrderEntity product);
        Task<bool> PutStatusOrder(Guid orderId, OrderEnum statusId);
        Task<List<OrderEntity>> GetOrders(OrderFilterRequest filter);
        Task<bool> DeleteOrder(Guid orderId);

    }
}

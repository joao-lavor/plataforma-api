using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Infra.Data.Entities;

namespace Plataforma.Core.Interfaces.Order
{
    public interface IOrderService
    {

        Task<DeafultMessage> PostOrder(OrderPostRequest order);
        Task<DeafultMessage> PostOrderItem(OrderItemPostRequest orderItem);
        Task<List<OrderView>> GetOrders(OrderFilterRequest filter);
        Task<DeafultMessage> PutCloseOrder(Guid orderId);
        Task<DeafultMessage> PutCancelOrder(Guid orderId);

    }
}

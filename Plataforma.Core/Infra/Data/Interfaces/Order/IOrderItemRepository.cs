using Plataforma.Core.Infra.Data.Entities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plataforma.Core.Infra.Data.Interfaces.Order
{
    public interface IOrderItemRepository
    {


        Task<OrderItemEntity> GetOrderItemById(string id);
        Task<bool> PostOrderItem(OrderItemEntity orderItem);
        Task<List<OrderItemEntity>> GetOrderItems(Guid orderId);
        Task<bool> DeleteOrderItem(Guid id);
    }
}

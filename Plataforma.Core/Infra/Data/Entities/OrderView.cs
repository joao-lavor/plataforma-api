using Plataforma.Core.Enums;

namespace Plataforma.Core.Infra.Data.Entities
{
    public class OrderView
    {
        public Guid OrderId { get; set; }
        public string CNPJ { get; set; }
        public decimal OrderTotal { get; set; }
        public OrderEnum OrderStatus { get; set; }

        public List<OrderItemView> Items { get; set; } = new List<OrderItemView>();
    }

    public class OrderItemView
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public decimal Value { get; set; }
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total { get; set; }
    }


}

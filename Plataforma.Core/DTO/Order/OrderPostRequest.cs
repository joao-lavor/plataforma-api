using Plataforma.Core.Enums;


namespace Plataforma.Core.DTO.Order
{
    public class OrderPostRequest
    {
        public string Document { get; set; }
        public decimal Total { get; set; }
        public OrderEnum Status { get; set; }
        public List<OrderItemRequest> Items { get; set; }
    }
    public class OrderItemRequest
    {
        public Guid ProductId { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total { get; set; }

    }
    public class OrderItemPostRequest
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total { get; set; }
    }
}

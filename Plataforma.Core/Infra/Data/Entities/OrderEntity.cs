using Plataforma.Core.Enums;

namespace Plataforma.Core.Infra.Data.Entities
{
    public class OrderEntity
    {
        public OrderEntity()
        {
                
        }
        public Guid Id { get; set; }
        public string Document { get; set; }
        public decimal Total { get; set; }
        public OrderEnum Status { get; set; }
    }
}

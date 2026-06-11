
namespace Plataforma.Core.DTO.Product
{
    public class ProductPutRequest
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public string ProductCode { get; set; }
        public bool IsActive { get; set; }
    }
}

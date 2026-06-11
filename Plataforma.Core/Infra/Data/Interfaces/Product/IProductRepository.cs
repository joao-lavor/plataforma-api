using Plataforma.Core.DTO.Product;
using Plataforma.Core.Infra.Data.Entities;

namespace Plataforma.Core.Infra.Data.Interfaces.Product
{
    public interface IProductRepository
    {
        Task<ProductEntity> GetProductById(Guid id);
        Task<bool> PostProduct(ProductEntity customer);
        Task<bool> PutProduct(ProductEntity customer);
        Task<bool> DeleteProduct(Guid id);
        Task<List<ProductEntity>> GetProducts(ProductFilterRequest filter);
        Task<bool> ExistsAllProducts(List<Guid> products);
    }
}

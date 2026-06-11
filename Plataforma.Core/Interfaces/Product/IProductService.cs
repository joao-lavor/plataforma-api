using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Infra.Data.Entities;

namespace Plataforma.Core.Interfaces.Product
{
    public interface IProductService
    {
        Task<ProductEntity> GetProductById(Guid id);
        Task<DeafultMessage> PostProduct(ProductPostRequest customer);
        Task<DeafultMessage> PutProduct(ProductPutRequest customer);
        Task<List<ProductEntity>> GetProducts(ProductFilterRequest filter);
        Task<DeafultMessage> DeleteProduct(Guid id);
    }
}

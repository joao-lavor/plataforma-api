using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Infra.Data.Entities;

namespace Plataforma.Core.Infra.Data.Interfaces.Customer
{
    public interface ICustomerRepository
    {
        Task<CustomerEntity> GetCustomerById(string id);
        Task<bool> PostCustomer(CustomerEntity customer);
        Task<bool> PutCustomer(CustomerEntity customer);
        Task<bool> DeleteCustomer(string id);
        Task<List<CustomerEntity>> GetCustomers(CustomerFilterRequest filter);
        Task<bool> PutCustomerAddress(CustomerEntity customer);
    }
}

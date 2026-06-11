using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Infra.Data.Entities;

namespace Plataforma.Core.Interfaces.Customer
{
    public interface ICustomerService
    {
        Task<CustomerEntity> GetCustomerById(string id);
        Task<List<CustomerEntity>> GetCustomers(CustomerFilterRequest filter);
        Task<DeafultMessage> PostCustomer(CustomerPostRequest customer);
        Task<DeafultMessage> PutCustomer(CustomerPutRequest customer);
        Task<DeafultMessage>PutCustomerAddress(string id, CustomerPutAddressRequest request);      
        Task<DeafultMessage> DeleteCustomer(string id);
    }
}

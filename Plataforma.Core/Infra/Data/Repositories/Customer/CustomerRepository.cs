using Dapper;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Infra.Interfaces;

namespace Plataforma.Core.Infra.Data.Repositories.Customer
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly IMySqlDbConnection _connection;
        private string _table = "customers";
        public CustomerRepository(IMySqlDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<CustomerEntity> GetCustomerById(string id)
        {
            var _sqlQuery = @$"select * from {_table} where id = @id";
            var _param = new { id };
            var _result = await _connection.QueryFirstOrDefaultAsync<CustomerEntity>(_sqlQuery, _param);
            return _result;
        }

        public async Task<bool> PostCustomer(CustomerEntity customer)
        {
            var _sqlQuery = @$"insert into {_table}
                       (id, name, document, email, birthDate, zipcode, street, number, complement, neighborhood, state, city, isActive)
                       values
                       (@id, @name, @document, @email, @birthDate, @zipcode, @street, @number, @complement, @neighborhood, @state, @city, @isActive)";

            var _param = new
            {
                id = customer.Id,
                name = customer.Name,
                document = customer.Document,
                email = customer.Email,
                birthDate = customer.BirthDate,
                zipcode = customer.ZipCode,
                street = customer.Street,
                number = customer.Number,
                complement = customer.Complement,
                neighborhood = customer.Neighborhood,
                state = customer.State,
                city = customer.City,
                isActive = customer.IsActive,
            };

            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }

        public async Task<bool> PutCustomer(CustomerEntity customer)
        {
            var _sqlQuery = @$"update {_table} set 
                       name = @name, 
                       document = @document, 
                       email = @email, 
                       birthDate = @birthDate, 
                       zipcode = @zipcode,
                       street = @street,
                       number = @number,
                       complement =  @complement,
                       neighborhood = @neighborhood,
                       state = @state,
                       city = @city,
                       isActive = @isActive
                       where id = @id";

            var _param = new
            {
                id = customer.Id,
                name = customer.Name,
                document = customer.Document,
                email = customer.Email,
                birthDate = customer.BirthDate,
                zipcode = customer.ZipCode,
                street = customer.Street,
                number = customer.Number,
                complement = customer.Complement,
                neighborhood = customer.Neighborhood,
                state = customer.State,
                city = customer.City,
                isActive = customer.IsActive,
            };

            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }

        public async Task<bool> DeleteCustomer(string id)
        {
            var _sqlQuery = @$"delete from {_table} where id = @id";
            var _param = new { id };

            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }

        public async Task<List<CustomerEntity>> GetCustomers(CustomerFilterRequest filter)
        {
            var _sqlQuery = @$"select * from {_table} WHERE 1=1";
            var parameters = new DynamicParameters();

            if (filter.Document != null)
            {
                _sqlQuery += " AND document = @document";
                parameters.Add("document", filter.Document);
            }

            if (filter.Name != null)
            {
                _sqlQuery += " AND name = @name";
                parameters.Add("name", filter.Name);
            }

            if (filter.Email != null)
            {
                _sqlQuery += " AND email = @email";
                parameters.Add("email", filter.Email);
            }

            var _result = await _connection.QueryAsync<CustomerEntity>(_sqlQuery, parameters);
            return _result.ToList();
        }

        public async Task<bool> PutCustomerAddress(CustomerEntity customer)
        {
            var _sqlQuery = @$"UPDATE {_table} SET
                       zipcode      = @zipcode,
                       street       = @street,
                       number       = @number,
                       complement   = @complement,
                       neighborhood = @neighborhood,
                       city         = @city,
                       state        = @state
                       WHERE id = @id";

            var _param = new
            {
                id = customer.Id,
                zipcode = customer.ZipCode,
                street = customer.Street,
                number = customer.Number,
                complement = customer.Complement,
                neighborhood = customer.Neighborhood,
                city = customer.City,
                state = customer.State
            };

            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }

    }
}

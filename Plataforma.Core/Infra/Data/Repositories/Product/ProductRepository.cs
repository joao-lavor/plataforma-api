using Dapper;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Infra.Interfaces;

namespace Plataforma.Core.Infra.Data.Repositories.Product
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMySqlDbConnection _connection;
        private string _table = "products";
        public ProductRepository(IMySqlDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<ProductEntity> GetProductById(Guid id)
        {
            var _sqlQuery = @$"select * from {_table} where id = @id";
            var _param = new { id };
            var _result = await _connection.QueryFirstOrDefaultAsync<ProductEntity>(_sqlQuery, _param);
            return _result;
        }

        public async Task<bool> PostProduct(ProductEntity product)
        {
            var _sqlQuery = @$"insert into {_table}(id, description, productCode, price, isActive)
                               values(@id, @description, @productCode, @price, @isActive)";
            var _param = new
            {
                id = product.Id,
                description = product.Description,
                price = product.Price,
                productCode = product.ProductCode,
                isActive = product.IsActive,
            };
            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }

        public async Task<bool> PutProduct(ProductEntity product)
        {
            var _sqlQuery = @$"update {_table} set 
                               description = @description, productCode = @productCode, price = @price, isActive = @isActive
                               where id = @id";
            var _param = new
            {
                id = product.Id,
                description = product.Description,
                price = product.Price,
                productCode = product.ProductCode,
                isActive = product.IsActive,
            };
            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }

        public async Task<bool> DeleteProduct(Guid id)
        {
            var _sqlQuery = @$"delete from {_table} where id = @id";
            var _param = new { id };

            var _result = await _connection.ExecuteAsync(_sqlQuery, _param);
            return _result > 0;
        }


        public async Task<bool> ExistsAllProducts(List<Guid> products)
        {
            if (products == null || products.Count == 0)
                return false;

            var sql = $"SELECT COUNT(*) FROM {_table} WHERE Id IN @Ids";
            var ids = products.Distinct().ToList();

            var count = await _connection.QueryFirstOrDefaultAsync<int>(sql, new { Ids = ids });
            return count == products.Distinct().Count();
        }

        public async Task<List<ProductEntity>> GetProducts(ProductFilterRequest filter)
        {
            var _sqlQuery = @$"select * from {_table} WHERE 1=1";
            var parameters = new DynamicParameters();

            if (filter.ProductCode != null)
            {
                _sqlQuery += " AND productCode = @productCode";
                parameters.Add("productCode", filter.ProductCode);
            }

            if (filter.Description != null)
            {
                _sqlQuery += " AND description = @description";
                parameters.Add("description", filter.Description);
            }

            var _result = await _connection.QueryAsync<ProductEntity>(_sqlQuery, parameters);
            return _result.ToList();
        }

    }
}

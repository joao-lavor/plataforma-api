using Microsoft.Extensions.Logging;
using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Interfaces.Product;
using Plataforma.Core.Validators.Product;


namespace Plataforma.Core.Services.Product
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ILogger<ProductService> _logger;
        public ProductService(IProductRepository repository, ILogger<ProductService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<ProductEntity> GetProductById(Guid id)
        {
            var result = await _repository.GetProductById(id);
            return result;
        }

        public async Task<DeafultMessage> PostProduct(ProductPostRequest product)
        {

            var _validation = new ProductPostRequestValidation();
            var _resultValidation = _validation.Validate(product);

            if (!_resultValidation.IsValid)
            {
                var _errorMessage = _resultValidation.Errors.First().ErrorMessage;
                _logger.LogWarning("Falha ao cadastrar produto message:{0}", _errorMessage);
                return new DeafultMessage("", _errorMessage, false);
            }

            var _entity = new ProductEntity
            {
                Id = Guid.NewGuid(),
                Description = product.Description,
                Price = product.Price,
                ProductCode = product.ProductCode,
                IsActive = product.IsActive,
            };

            //Obtendo cliente por codigo de produto
            var _hasProductByCode = await GetProductByFilter(new ProductFilterRequest { ProductCode = product.ProductCode });

            //Validando antes de cadastrar se ja existe algum produto com o codigo de produto em questão
            if (_hasProductByCode != null)
                return new DeafultMessage("", PlataformaErrors.Product_Code_Cannot_Be_Duplicated.GetDescription(), false);

            var result = await _repository.PostProduct(_entity);

            if (result)
            {
                _logger.LogInformation("Produto cadastrado com sucesso id:{0}", _entity.Id);
                return new DeafultMessage(_entity.Id.ToString(), "Produto Cadastrado com sucesso!", true);
            }
            return new DeafultMessage("", PlataformaErrors.Customer_Post_cannot_Be_Save.GetDescription(), false);
        }

        public async Task<DeafultMessage> PutProduct(ProductPutRequest product)
        {

            //Regra de negocio validação de request
            var _validation = new ProductPutRequestValidation();
            var _resultValidation = _validation.Validate(product);

            if (!_resultValidation.IsValid)
            {
                var _errorMessage = _resultValidation.Errors.First().ErrorMessage;
                return new DeafultMessage("", _errorMessage, false);
            }


            //Regra de negocio, existencia do cliente
            var _hasProduct = await _repository.GetProductById(product.Id);
            if (_hasProduct == null)
                return new DeafultMessage("", PlataformaErrors.Product_ProductId_is_Invalid.GetDescription(), false);

            //Obtendo cliente por codigo de produto
            var _hasProductByCode = await GetProductByFilter(new ProductFilterRequest {ProductCode = product.ProductCode });

            //Validando antes de cadastrar se ja existe algum produto com o codigo de produto em questão
            if (_hasProductByCode != null && _hasProductByCode.Id != product.Id)
                return new DeafultMessage("", PlataformaErrors.Product_Code_Cannot_Be_Duplicated.GetDescription(), false);



            var _entity = new ProductEntity
            {
                Id = product.Id,
                Description = product.Description,
                Price = product.Price,
                ProductCode = product.ProductCode,
                IsActive = product.IsActive,
            };


            var result = await _repository.PutProduct(_entity);

            if (result)
                return new DeafultMessage(_entity.Id.ToString(), "Produto Atualizado com sucesso!", true);

            return new DeafultMessage(_entity.Id.ToString(), PlataformaErrors.Customer_Put_cannot_Be_Save.GetDescription(), false);
        }

        private async Task<ProductEntity> GetProductByFilter(ProductFilterRequest filter)
        {
            var _customer = await _repository.GetProducts(filter);
            var _customerResult = _customer.FirstOrDefault();
            return _customerResult;
        }

        public async Task<List<ProductEntity>> GetProducts(ProductFilterRequest filter)
        {
            var result = await _repository.GetProducts(filter);
            return result;
        }

        public async Task<DeafultMessage> DeleteProduct(Guid id)
        {

            if (string.IsNullOrEmpty(id.ToString()))
                return new DeafultMessage("", "É necessário informar o identificador do produto", false);

            var _hasCustomer = await _repository.GetProductById(id);

            if (_hasCustomer == null)
                return new DeafultMessage("", PlataformaErrors.Customer_Customer_Is_Invalid.GetDescription(), false);

            var result = await _repository.DeleteProduct(id);
            if (result)
                return new DeafultMessage(id.ToString(), "Produto excluído com sucesso!", true);

            return new DeafultMessage(id.ToString(), "Falha ao excluir produto", false);
        }

    }
}

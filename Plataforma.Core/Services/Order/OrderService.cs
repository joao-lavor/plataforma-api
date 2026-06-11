using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Order;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Order;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Interfaces.Order;
using Plataforma.Core.Validators.Order;

namespace Plataforma.Core.Services.Order
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IOrderItemRepository _repositoryItem;
        private readonly IProductRepository _repositoryProduct;

        public OrderService(IOrderRepository repository, IOrderItemRepository repositoryItem, IProductRepository repositoryProduct)
        {
            this._repository = repository;
            this._repositoryItem = repositoryItem;
            this._repositoryProduct = repositoryProduct;
        }
        public async Task<DeafultMessage> PostOrder(OrderPostRequest order)
        {

            var _validation = new OrderPostRequestValidation();
            var _resultValidation = _validation.Validate(order);
            if (!_resultValidation.IsValid)
            {
                var _errorMessage = _resultValidation.Errors.First().ErrorMessage;
                return new DeafultMessage("", _errorMessage, false);
            }

            /*
            var productIds = order.Items
                 .Select(x => x.ProductId)
                 .Distinct()
                 .ToList();

            var _hasProducts = await _repositoryProduct.ExistsAllProducts(productIds);
            */

            // comentar
            var (_hasProducts, _invalidProducts) = await ProductValitation(order.Items);
            if (!_hasProducts)
                return new DeafultMessage("", $"Existem itens na lista que são inválidos: {_invalidProducts}", false);



            var _entity = new OrderEntity
            {
                Id = Guid.NewGuid(),
                Status = order.Status,
                Total = order.Total,
                Document = order.Document,
            };

            // Gravar o pedido
            var result = await _repository.PostOrder(_entity);

            if (!result)
                return new DeafultMessage("", PlataformaErrors.Customer_Post_cannot_Be_Save.GetDescription(), false);

            var _resultItens = await InsertOrderItem(order.Items, _entity.Id);


            if (!_resultItens.Success)
            {
                await _repository.DeleteOrder(_entity.Id);
                return new DeafultMessage("", PlataformaErrors.Customer_Post_cannot_Be_Save.GetDescription(), false);
            }
            return new DeafultMessage(_entity.Id.ToString(), "Pedido Cadastrado com sucesso!", true);
        }
        private async Task<(bool,string)> ProductValitation(List<OrderItemRequest> items)
        {
            bool _hasProducts = false;
            var _invalidProducts = "";

            foreach (var item in items)
            {
                var _hasItem = await _repositoryProduct.GetProductById(item.ProductId);
                if (_hasItem == null)
                    _invalidProducts = _invalidProducts + $"{item.ProductId} é invalido; ";
            }
            
            _hasProducts = string.IsNullOrEmpty(_invalidProducts);
            return (_hasProducts, _invalidProducts);
        }
        private async Task<DeafultMessage> InsertOrderItem(List<OrderItemRequest> items, Guid orderId)
        {
            int _countSucces = 0;
            foreach (var item in items)
            {
                var _itemEntity = new OrderItemEntity
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    Total = item.Total,
                    ProductId = item.ProductId,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    Description = item.Description
                };
                // Gravar o item do pedido
                var result = await _repositoryItem.PostOrderItem(_itemEntity);

                if (result)
                    _countSucces++;
            }


            if (_countSucces == items.Count)
                return new DeafultMessage(orderId.ToString(), "Itens de Pedido Cadastrados com sucesso!", true);

            return new DeafultMessage(orderId.ToString(), "Falha ao cadastrar itens do pedido", false);
        }
        public async Task<DeafultMessage> PostOrderItem(OrderItemPostRequest orderItem)
        {

            var _validation = new OrderItemPostRequestValidation();
            var _resultValidation = _validation.Validate(orderItem);
            if (!_resultValidation.IsValid)
            {
                var _errorMessage = _resultValidation.Errors.First().ErrorMessage;
                return new DeafultMessage("", _errorMessage, false);
            }


            var hasOrder = await _repository.GetOrders(new OrderFilterRequest { Id = orderItem.OrderId });
            if (hasOrder.Count == 0)
                return new DeafultMessage(orderItem.OrderId.ToString(), "Pedido Inválido ou inexistente", false);


            var _hasProducts = await _repositoryProduct.GetProductById(orderItem.ProductId);
            if (_hasProducts == null)
                return new DeafultMessage(orderItem.OrderId.ToString(), "Produto Inválido ou inexistente", false);

            var _itemEntity = new OrderItemEntity
            {
                Id = Guid.NewGuid(),
                OrderId = orderItem.OrderId,
                Total = orderItem.Total,
                ProductId = orderItem.ProductId,
                Price = orderItem.Price,
                Description = orderItem.Description
            };

            // Gravar o item do pedido
            var result = await _repositoryItem.PostOrderItem(_itemEntity);

            return new DeafultMessage(_itemEntity.Id.ToString(), "Item de Pedido Cadastrado com sucesso!", true);

        }
        public async Task<DeafultMessage> PutCloseOrder(Guid orderId)
        {

            var hasOrder = await _repository.GetOrders(new OrderFilterRequest { Id = orderId });
            if (hasOrder.Count == 0)
                return new DeafultMessage(orderId.ToString(), "Pedido Inválido ou inexistente", false);


            var _result = await _repository.PutStatusOrder(orderId, OrderEnum.Closed);

            if (_result)
                return new DeafultMessage(orderId.ToString(), "Pedido Cadastrado com sucesso!", true);

            return new DeafultMessage(orderId.ToString(), "Falha ao alterar status do pedido!", false);
        }
        public async Task<DeafultMessage> PutCancelOrder(Guid orderId)
        {
            var hasOrder = await _repository.GetOrders(new OrderFilterRequest { Id = orderId });
            if (hasOrder.Count == 0)
                return new DeafultMessage(orderId.ToString(), "Pedido Inválido ou inexistente", false);


            var _result = await _repository.PutStatusOrder(orderId, OrderEnum.Canceled);

            if (_result)
                return new DeafultMessage(orderId.ToString(), "Pedido Cadastrado com sucesso!", true);

            return new DeafultMessage(orderId.ToString(), "Falha ao alterar status do pedido!", false);
        }
        public async Task<List<OrderView>> GetOrders(OrderFilterRequest filter)
        {
            var _orders = await _repository.GetOrders(filter);
            var _result = await MapperOrders(_orders);
            return _result;
        }
        private async Task<List<OrderView>> MapperOrders(List<OrderEntity> orders)
        {
            List<OrderView> result = new List<OrderView>();

            foreach (var order in orders)
            {
                //Obtendo os itens do pedido
                var _item = await _repositoryItem.GetOrderItems(order.Id);

                //Mapeando os itens de pedido da Entity para a view
                var _itemMapped = MapperOrderItems(_item);

                result.Add(new OrderView
                {
                    CNPJ = order.Document,
                    OrderId = order.Id,
                    Items = _itemMapped,
                    OrderStatus = order.Status,
                    OrderTotal = order.Total,
                });
            }

            return result;

        }
        private List<OrderItemView> MapperOrderItems(List<OrderItemEntity> orderItems)
        {
            List<OrderItemView> result = new List<OrderItemView>();

            foreach (var orderItem in orderItems)
            {
                result.Add(new OrderItemView
                {
                    Name = orderItem.Description,
                    Id = orderItem.Id,
                    Value = orderItem.Price,
                    ProductId = orderItem.ProductId,
                    Quantity = orderItem.Quantity,
                    Total = orderItem.Total
                });
            }
            return result;
        }

    }
}

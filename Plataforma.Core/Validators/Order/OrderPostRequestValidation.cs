using FluentValidation;
using Plataforma.Core.DTO.Order;


namespace Plataforma.Core.Validators.Order
{
    public class OrderPostRequestValidation : AbstractValidator<OrderPostRequest>
    {
        public OrderPostRequestValidation()
        {
            RuleFor(order => order.Document)
             .NotEmpty()
             .WithMessage("É necessário informar o documento do cliente");
            
            RuleFor(order => order.Total)
             .GreaterThan(0)
             .WithMessage("Valor total do pedido precisa ser maior que zero");
            
            RuleFor(order => order.Items)
                .NotEmpty()
                .WithMessage("O pedido deve possuir pelo menos um item");

            RuleForEach(order => order.Items)
                .SetValidator(new OrderItemRequestValidator());
        }
    }
}

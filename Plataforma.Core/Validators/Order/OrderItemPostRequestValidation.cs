using FluentValidation;
using Plataforma.Core.DTO.Order;


namespace Plataforma.Core.Validators.Order
{
    public class OrderItemPostRequestValidation : AbstractValidator<OrderItemPostRequest>
    {
        public OrderItemPostRequestValidation()
        {
            RuleFor(x => x.OrderId)
                .NotEmpty()
                .WithMessage("OrderId é obrigatório");

            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("ProductId é obrigatório");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Descrição do item é obrigatória")
                .MaximumLength(200)
                .WithMessage("Descrição deve ter no máximo 200 caracteres");

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Preço deve ser maior que zero");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantidade deve ser maior que zero");

            RuleFor(x => x.Total)
                .GreaterThan(0)
                .WithMessage("Total do item deve ser maior que zero");

            RuleFor(x => x)
                .Must(x => x.Total == (x.Price * x.Quantity))
                .WithMessage("Total do item deve ser igual a Preço x Quantidade");
        }
    }
}

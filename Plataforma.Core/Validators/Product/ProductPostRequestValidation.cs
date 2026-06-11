using FluentValidation;
using Plataforma.Core.DTO.Product;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;

namespace Plataforma.Core.Validators.Product
{
    public class ProductPostRequestValidation : AbstractValidator<ProductPostRequest>
    {
        public ProductPostRequestValidation()
        {
            RuleFor(customer => customer.Description)
             .NotEmpty()
             .WithMessage(PlataformaErrors.Product_Post_Description_Cannot_Be_Null_Or_Empty.GetDescription());

            RuleFor(customer => customer.ProductCode)
             .NotEmpty()
             .WithMessage(PlataformaErrors.Product_Post_ProductCode_Cannot_Be_Null_Or_Empty.GetDescription());

            RuleFor(customer => customer.Price)
             .GreaterThan(0)
             .WithMessage(PlataformaErrors.Product_Price_Cannot_Be_Zero.GetDescription());
        }
    }
}

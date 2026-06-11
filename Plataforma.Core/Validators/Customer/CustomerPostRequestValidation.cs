using FluentValidation;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;

namespace Plataforma.Core.Validators.Customer
{
    public class CustomerPostRequestValidation : AbstractValidator<CustomerPostRequest>
    {
        public CustomerPostRequestValidation()
        {
            RuleFor(customer => customer.Name)
             .NotEmpty()
             .WithMessage(PlataformaErrors.Customer_Post_Name_Cannot_Be_Null_Or_Empty.GetDescription());

            RuleFor(customer => customer.Document)
             .NotEmpty()
             .WithMessage(PlataformaErrors.Customer_Post_Document_Cannot_Be_Null_Or_Empty.GetDescription());

            RuleFor(customer => customer.Email)
             .NotEmpty()
             .WithMessage(PlataformaErrors.Customer_Post_Email_Cannot_Be_Null_Or_Empty.GetDescription());
        }
    }
}

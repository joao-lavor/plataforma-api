using FluentValidation;
using Plataforma.Core.DTO.Customer;


namespace Plataforma.Core.Validators.Customer
{
    public class CustomerPutRequestValidation : AbstractValidator<CustomerPutRequest>
    {
        public CustomerPutRequestValidation()
        {

            RuleFor(customer => customer.Id)
             .NotEmpty()
             .WithMessage("É necessário informar o id do cliente");

            RuleFor(customer => customer.Name)
             .NotEmpty()
             .WithMessage("É necessário informar o nome do cliente");

            RuleFor(customer => customer.Document)
             .NotEmpty()
             .WithMessage("É necessário informar o documento do cliente");

            RuleFor(customer => customer.Email)
             .NotEmpty()
             .WithMessage("É necessário informar o e-mail do cliente");
        }
    }
}

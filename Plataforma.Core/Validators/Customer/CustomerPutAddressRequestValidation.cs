using FluentValidation;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Validators.ExternalApi;

namespace Plataforma.Core.Validators.Customer
{
    public class CustomerPutAddressRequestValidation : AbstractValidator<CustomerPutAddressRequest>
    {
        public CustomerPutAddressRequestValidation() 
        {
            RuleFor(x => x.ZipCode)
             // .NotEmpty()
             // .WithMessage("CEP não pode ser vazio")
              .SetValidator(new CepRequestValidation());

            RuleFor(x => x.Number)
                .NotEmpty()
                .WithMessage("Numero do endereço é obrigatório");

        }
    }
}

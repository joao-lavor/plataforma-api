using FluentValidation;

namespace Plataforma.Core.Validators.ExternalApi
{
    public class CepRequestValidation : AbstractValidator<string>
    {
        public CepRequestValidation() 
        {
            RuleFor(cep => cep)
                .NotEmpty()
                .WithMessage("CEP não pode ser vazio")

                .Must(cep => cep.Replace("-", "").Length == 8)
                .WithMessage("CEP deve conter exatamente 8 digítos")

                .Must(cep => cep.All(char.IsDigit))
                .WithMessage("CEP deve conter apenas números");
        }
    }
}

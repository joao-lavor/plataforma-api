using DocumentValidator;
using EmailValidation;

using Plataforma.Core.DTO;
using Plataforma.Core.DTO.Customer;
using Plataforma.Core.Enums;
using Plataforma.Core.Extensions;
using Plataforma.Core.Infra.Data.Entities;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Interfaces.Customer;
using Plataforma.Core.Validators.Customer;

namespace Plataforma.Core.Services.Customer
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerEntity> GetCustomerById(string id)
        {
            var result = await _customerRepository.GetCustomerById(id);
            return result;
        }

        public async Task<DeafultMessage> PostCustomer(CustomerPostRequest customer)
        {

            var _validation = new CustomerPostRequestValidation();
            var _resultValidation = _validation.Validate(customer);

            if (!_resultValidation.IsValid)
            {
                var _errorMessage = _resultValidation.Errors.First().ErrorMessage;
                return new DeafultMessage("", _errorMessage, false);
            }

            //Validação se o email é valido
            if (!EmailValidator.Validate(customer.Email))
                return new DeafultMessage("", PlataformaErrors.Customer_Post_Email_Is_Invalid.GetDescription(), false);

            //Validação se o documento é valido
            if (!CpfValidation.Validate(customer.Document))
                return new DeafultMessage("", PlataformaErrors.Customer_Post_Document_Is_Invalid.GetDescription(), false);

            //Obtendo cliente por documento
            var _hasCustomerByDocument = await GetCustomerByFilter(new CustomerFilterRequest { Document = customer.Document });

            //Validando antes de cadastrar se ja existe o cliente para o documento
            if (_hasCustomerByDocument != null)
                return new DeafultMessage("", PlataformaErrors.Customer_Document_Cannot_Be_Duplicated.GetDescription(), false);

            var _hasCustomerByEmail = await GetCustomerByFilter(new CustomerFilterRequest { Email = customer.Email });

            if (_hasCustomerByEmail != null)
                return new DeafultMessage("", PlataformaErrors.Customer_Email_Cannot_Be_Duplicated.GetDescription(), false);

            var _entity = new CustomerEntity
            {
                Id = Guid.NewGuid(),
                Name = customer.Name,
                Document = customer.Document,
                Email = customer.Email,
                IsActive = customer.IsActive,
                BirthDate = customer.BirthDate,
                ZipCode = customer.ZipCode,
                Street = customer.Street,
                Number = customer.Number,
                Complement = customer.Complement,
                Neighborhood = customer.Neighborhood,
                State = customer.State,
                City = customer.City,
            };

            var result = await _customerRepository.PostCustomer(_entity);

            if (result)
                return new DeafultMessage(_entity.Id.ToString(), "Cliente Cadastrado com sucesso!", true);

            return new DeafultMessage("", PlataformaErrors.Customer_Post_cannot_Be_Save.GetDescription(), false);
        }

        public async Task<DeafultMessage> PutCustomer(CustomerPutRequest customer)
        {

            //Regra de negocio validação de request
            var _validation = new CustomerPutRequestValidation();
            var _resultValidation = _validation.Validate(customer);

            if (!_resultValidation.IsValid)
            {
                var _errorMessage = _resultValidation.Errors.First().ErrorMessage;
                return new DeafultMessage("", _errorMessage, false);
            }

            //Validação se o email é valido
            if (!EmailValidator.Validate(customer.Email))
                return new DeafultMessage("", PlataformaErrors.Customer_Post_Email_Is_Invalid.GetDescription(), false);

            //Validação se o documento é valido
            if (!CpfValidation.Validate(customer.Document))
                return new DeafultMessage("", PlataformaErrors.Customer_Post_Document_Is_Invalid.GetDescription(), false);


            //Regra de negocio, existencia do cliente
            var _hasCustomer = await _customerRepository.GetCustomerById(customer.Id.ToString());
            if (_hasCustomer == null)
                return new DeafultMessage("", PlataformaErrors.Customer_Customer_Is_Invalid.GetDescription(), false);


            //Obtendo cliente por documento
            var _hasCustomerByDocument = await GetCustomerByFilter(new CustomerFilterRequest { Document = customer.Document });

            //Validação se o documento em questão ja não existe para outro cliente
            if (_hasCustomerByDocument != null && _hasCustomerByDocument.Id != customer.Id)
                return new DeafultMessage("", PlataformaErrors.Customer_Document_Cannot_Be_Duplicated.GetDescription(), false);

            //Validação se o email em questão ja não existe para outro cliente
            var _hasCustomerByEmail = await GetCustomerByFilter(new CustomerFilterRequest { Email = customer.Email });

            if (_hasCustomerByEmail != null && _hasCustomerByEmail.Id != customer.Id)
                return new DeafultMessage("", PlataformaErrors.Customer_Email_Cannot_Be_Duplicated.GetDescription(), false);

            var _entity = new CustomerEntity
            {
                Id = customer.Id,
                Name = customer.Name,
                Document = customer.Document,
                Email = customer.Email,
                IsActive = customer.IsActive,
                BirthDate = customer.BirthDate,
                ZipCode = customer.ZipCode,
                Street = customer.Street,
                Number = customer.Number,
                Complement = customer.Complement,
                Neighborhood = customer.Neighborhood,
                State = customer.State,
                City = customer.City,
            };


            var result = await _customerRepository.PutCustomer(_entity);

            if (result)
                return new DeafultMessage(_entity.Id.ToString(), "Cliente Atualizado com sucesso!", true);

            return new DeafultMessage(_entity.Id.ToString(), PlataformaErrors.Customer_Put_cannot_Be_Save.GetDescription(), false);
        }

        private async Task<CustomerEntity> GetCustomerByFilter(CustomerFilterRequest filter)
        {
            var _customer = await _customerRepository.GetCustomers(filter);
            var _customerResult = _customer.FirstOrDefault();
            return _customerResult;
        }

        public async Task<List<CustomerEntity>> GetCustomers(CustomerFilterRequest filter)
        {
            var result = await _customerRepository.GetCustomers(filter);
            return result;
        }

        public async Task<DeafultMessage> DeleteCustomer(string id)
        {

            if (string.IsNullOrEmpty(id))
                return new DeafultMessage("", "É necessário informar o identificador do cliente", false);

            var _hasCustomer = await _customerRepository.GetCustomerById(id);

            if (_hasCustomer == null)
                return new DeafultMessage("", PlataformaErrors.Customer_Customer_Is_Invalid.GetDescription(), false);

            var result = await _customerRepository.DeleteCustomer(id);
            if (result)
                return new DeafultMessage(id, "Cliente excluído com sucesso!", true);

            return new DeafultMessage(id, "Falha ao excluir cliente", false);
        }

        public async Task<DeafultMessage> PutCustomerAddress(string id, CustomerPutAddressRequest request)
        {
            var validator = new CustomerPutAddressRequestValidation();
            var resultValidation = validator.Validate(request);

            if (!resultValidation.IsValid)
                return new DeafultMessage("", resultValidation.Errors.First().ErrorMessage, false);

            try
            {
                var customer = await _customerRepository.GetCustomerById(id);

                if (customer == null)
                    return new DeafultMessage("", PlataformaErrors.Customer_Customer_Is_Invalid.GetDescription(), false);

                customer.ZipCode = request.ZipCode;
                customer.Street = request.Street;
                customer.Number = request.Number;
                customer.Complement = request.Complement;
                customer.Neighborhood = request.Neighborhood;
                customer.City = request.City;
                customer.State = request.State;

                var result = await _customerRepository.PutCustomerAddress(customer);

                if (!result)
                    return new DeafultMessage("", "Falha ao atualizar endereço do cliente", false);

                return new DeafultMessage(id, "Endereço salvo com sucesso!", true);
            }
            catch (Exception)
            {
                return new DeafultMessage("", "Erro interno ao atualizar endereço", false);
            }
        }

    }
}

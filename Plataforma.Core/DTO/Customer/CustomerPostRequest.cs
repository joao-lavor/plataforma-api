namespace Plataforma.Core.DTO.Customer
{
    /// <summary>
    /// Classe responsável por receber solicitação de um cadastro de cliente
    /// </summary>
    public class CustomerPostRequest
    {
        public string Name { get; set; }

        public DateTime BirthDate { get; set; }

        public string Document { get; set; }

        public bool IsActive { get; set; }

        public string Email { get; set; }

        public string ZipCode { get; set; }

        public string Street { get; set; }

        public string Number { get; set; }

        public string Complement { get; set; }
        public string Neighborhood { get; set; }

        public string State { get; set; }

        public string City { get; set; }
    }
}
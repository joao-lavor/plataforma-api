using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plataforma.Core.Infra.Data.Entities
{
    [Table("customers")]
    public class CustomerEntity
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("document")]
        public string Document { get; set; }

        [Column("birthDate")]
        public DateTime BirthDate { get; set; }

        [Column("zipcode")]
        public string ZipCode { get; set; }

        [Column("street")]
        public string Street { get; set; }

        [Column("number")]
        public string Number { get; set; }

        [Column("complement")]
        public string? Complement { get; set; }

        [Column("neighborhood")]
        public string Neighborhood { get; set; }

        [Column("state")]
        public string State { get; set; }

        [Column("city")]
        public string City { get; set; }

        [Column("createdDate")]
        public DateTime CreatedDate { get; set; }

        [Column("isActive")]
        public bool IsActive { get; set; }
    }
}

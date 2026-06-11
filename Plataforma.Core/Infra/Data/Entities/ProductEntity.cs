using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plataforma.Core.Infra.Data.Entities
{

    [Table("products")]
    public class ProductEntity
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("productCode")]
        public string ProductCode { get; set; }

        [Column("price")]
        public double Price { get; set; }

        [Column("createdDate")]
        public DateTime CreatedDate { get; set; }

        [Column("isActive")]
        public bool IsActive { get; set; }
    }
}

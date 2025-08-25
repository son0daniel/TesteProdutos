using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produtos.Models.Entities
{
    [Table("product")]
    public class Product
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("uid")]
        [MaxLength(36)]
        public string Uid { get; set; } = string.Empty;

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("price")]
        public decimal Price { get; set; }

        [ForeignKey("category_id")]
        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;
    }
}

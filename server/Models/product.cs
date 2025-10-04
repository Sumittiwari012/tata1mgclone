using System.ComponentModel.DataAnnotations.Schema;
namespace API.Models
{
    public class product:BaseEntity
    {
        public String Name { get; set; }

        public String Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public long CatId { get; set; }

        [ForeignKey(nameof(CatId))] // explicitly map FK
        public mcategory mcategory { get; set; }


    }
}

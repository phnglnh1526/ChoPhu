using System.ComponentModel.DataAnnotations;

namespace ChoPhu.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required,StringLength(50)]
        public string? CategoryName { get; set; }
        [Required,StringLength(200)]
        public string? Description { get; set; }
        [Required]
        public int CreatedDate { get; set; }
        //Navigation
        public ICollection<Product>? Products { get; set; }
    }
}

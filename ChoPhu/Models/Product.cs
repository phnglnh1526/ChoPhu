using System.ComponentModel.DataAnnotations;

namespace ChoPhu.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required,StringLength(50)]
        public string? ProductName { get; set; }
        [Required,StringLength(50)]
        public string? Description { get; set; }
        [Required,Range(0.01,double.MaxValue)]
        public decimal Price { get; set; }
        //khoa ngoai
        public int CategoryId { get; set; }
        //Nagivation
        public Category? Category { get; set; }

    }
}

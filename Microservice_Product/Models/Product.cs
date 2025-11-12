using System.ComponentModel.DataAnnotations;

namespace ProductsMicroService.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; } = 0;
    }
}
using System.ComponentModel.DataAnnotations;

namespace SklepInterrnetowy.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        public int OrderId { get; set; }
        public Order? Order { get; set; }
    }
}

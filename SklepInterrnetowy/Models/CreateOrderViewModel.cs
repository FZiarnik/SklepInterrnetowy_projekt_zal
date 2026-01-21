using System.ComponentModel.DataAnnotations;

namespace SklepInterrnetowy.Models
{
    public class CreateOrderViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}

using System.ComponentModel.DataAnnotations;

namespace SklepInterrnetowy.Models.Dto
{
    public class ProductCreateUpdateDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}

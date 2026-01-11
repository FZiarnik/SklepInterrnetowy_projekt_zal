using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SklepInterrnetowy.Models
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public string UserId { get; set; } = string.Empty;

        public IdentityUser? User { get; set; }

        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace MenuCartApp.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int MenuItemId { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
        public virtual MenuItem MenuItem { get; set; }
    }
}

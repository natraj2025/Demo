using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MenuCartApp.Models
{
    public class MenuItem
    {
        [Key]
        public int MenuItemId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Range(0.01, 99999.99)]
        public decimal Price { get; set; }

        [StringLength(10)]
        public string Active { get; set; }

        [Required]
        public DateTime DateOfLaunch { get; set; }

        [StringLength(50)]
        public string Category { get; set; }

        [StringLength(10)]
        public string FreeDelivery { get; set; }

        // Navigation property
        public virtual ICollection<Cart> CartItems { get; set; }

        public MenuItem()
        {
            CartItems = new List<Cart>();
        }
    }
}

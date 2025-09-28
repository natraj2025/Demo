using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MenuCartApp.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string UserName { get; set; }

        // Navigation property
        public virtual ICollection<Cart> CartItems { get; set; }

        public User()
        {
            CartItems = new List<Cart>();
        }
    }
}

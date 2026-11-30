using System.ComponentModel.DataAnnotations;
using EcommerceApp.Models.Cart;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; } = "";

        [Required]
        [Range(typeof(decimal), "1", "1000000")]
        [Precision(16,2)]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = "";

        [Required]
        public string Category { get; set; } = "";

        [Required]
        public string ImagePath { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        [Required]
        public string SellerId { get; set; } = string.Empty;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}

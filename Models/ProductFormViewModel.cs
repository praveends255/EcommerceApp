using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using EcommerceApp.Models.Validation;
namespace EcommerceApp.Models
{
    public class ProductFormViewModel
    {
        public int ProductId { get; set; }

        [Required]
        [MaxLength(100)]
        [MinLength(3)]
        public string ProductName { get; set; } = "";

        [Range(typeof(decimal), "1", "10000000")]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(500)]
        [MinLength(10)]
        public string Description { get; set; } = "";

        [Required]
        [MaxLength(100)]
        [MinLength(3)]
        public string Category { get; set; } = "";

        public string? ExistingImagePath { get; set; }

        [ImageValidation]
        public IFormFile? ImageFile { get; set; }
    }
}

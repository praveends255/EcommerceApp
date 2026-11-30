using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace EcommerceApp.Models.Validation
{
    public class ImageValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid( object? value, ValidationContext validationContext)
        {
            if(value == null)
            {
                return ValidationResult.Success;
            }

            if (value is not IFormFile)
            {
                return new ValidationResult("Invalid File");
            }

            var file = (IFormFile)value;
            if(file.Length == 0)
            {
                return new ValidationResult("Please select a file");
            }
            else if(file.Length > 2 * (1024*1024))
            {
                return new ValidationResult("Please select a file smaller then 2 Mb");
            }
            string extension = Path.GetExtension(file.FileName).ToLower();

            if ((extension == ".jpg") || (extension == ".png") || (extension == ".jpeg")
                || (extension == ".webp"))
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult("Only JPG, JPEG, PNG and WEBP images are allowed.");
            }
           
        }
    }
}

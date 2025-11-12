
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GameZone.Attributes
{
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxFileSizeInBytes;
        public MaxFileSizeAttribute(int maxFileSizeInBytes)
        {
            _maxFileSizeInBytes = maxFileSizeInBytes;
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                if (file.Length > _maxFileSizeInBytes)
                {
                    return new ValidationResult($"Maximum allowed file size is {_maxFileSizeInBytes} bytes");
                }
                else
                {
                    return ValidationResult.Success;
                }
            }
            return null;
        }
    }
}

using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GameZone.Core.Helpers.Attributes
{
    public class AllowedExtenstionsAttribute : ValidationAttribute
    {
        private readonly string _allowedExtenstions;
        public AllowedExtenstionsAttribute(string allowedExtenstions)
        {
            _allowedExtenstions = allowedExtenstions;
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                var extenstion = Path.GetExtension(file.FileName);

                var isAllowed = _allowedExtenstions.Split(',').Contains(extenstion, StringComparer.OrdinalIgnoreCase);

                if (!isAllowed)
                {
                    return new ValidationResult($"Only {_allowedExtenstions} are allowed! ");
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

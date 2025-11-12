using GameZone.Core.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace GameZone.Core.DTO
{
    public class CategoryUpdateRequest
    {
        [Required]
        public Guid CategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        public string CategoryName { get; set; } = null!;

        public Category ToCategory()
        {
            return new Category
            {
                Id = CategoryId,
                Name = CategoryName
            };
        }
    }
}

using GameZone.Core.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace GameZone.Core.DTO
{
    public class CategoryAddRequest
    {
        [Required(ErrorMessage = "Category name is required")]
        public string Name { get; set; }= null!;


        public Category ToCategory()
        {
            return new Category
            {
                Name = Name
            };
        }
    }
}

using GameZone.Core.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Core.Domain.RepositoryContracts
{
    public interface ICategoriesRepository
    {

        Task<IEnumerable<SelectListItem>> GetCategories();

        Task<IEnumerable<Category>> GetAllCategories();

        Task<Category> AddCategory(Category category);

        Task<Category?> GetCategoryById(Guid id);
        Task<Category> UpdateCategory(Category category);

        Task<bool> DeleteCategory(Guid id);

    }
}

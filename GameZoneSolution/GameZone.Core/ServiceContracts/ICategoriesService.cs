using GameZone.Core.DTO;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Core.ServiceContracts
{
    public interface ICategoriesService
    {
        Task<IEnumerable<SelectListItem>> GetCategories();

        Task<IEnumerable<CategoryResponse>> GetAllCategories();

        Task<CategoryResponse> AddCategory(CategoryAddRequest categoryAddRequest);

        Task<CategoryResponse?> GetCategoryById(Guid? categoryId);

        Task<CategoryResponse> UpdateCategory(CategoryUpdateRequest? categoryUpdateRequest);

        Task<bool> DeleteCategory(Guid? categoryId);

    }
}

using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Core.DTO;
using GameZone.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Helpers;

namespace GameZone.Core.Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly ICategoriesRepository _categoriesRepository;
        public CategoriesService(ICategoriesRepository categoriesRepository)
        {
            _categoriesRepository = categoriesRepository;
        }

        public async Task<CategoryResponse> AddCategory(CategoryAddRequest categoryAddRequest)
        {
            if (categoryAddRequest == null)
            {
                throw new ArgumentNullException(nameof(categoryAddRequest));
            }
            ValidationHelper.ModelValidation(categoryAddRequest);

            var category = categoryAddRequest.ToCategory();
            category.Id = Guid.NewGuid();

            var cat = await _categoriesRepository.AddCategory(category);

            return cat.ToCategoryResponse();
        }

        public async Task<bool> DeleteCategory(Guid? categoryId)
        {
            if (categoryId == null) return false;
            var c = await _categoriesRepository.GetCategoryById(categoryId.Value);
            if (c == null) throw new Exception("Given Category dosn't Exist");

            await _categoriesRepository.DeleteCategory(c.Id);

            return true;
        }

        public async Task<IEnumerable<CategoryResponse>> GetAllCategories()
        {
            var catrgory = await _categoriesRepository.GetAllCategories();
            return catrgory.Select(g => g.ToCategoryResponse()).ToList();
        }

        public async Task<IEnumerable<SelectListItem>> GetCategories()
        {
            return await _categoriesRepository.GetCategories();
        }

        public async Task<CategoryResponse?> GetCategoryById(Guid? categoryId)
        {
            if (categoryId == null || categoryId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(categoryId));
            }
            var result = await _categoriesRepository.GetCategoryById(categoryId.Value);

            if (result == null)
            {
                return null;
            }
            return result.ToCategoryResponse();
        }

        public async Task<CategoryResponse> UpdateCategory(CategoryUpdateRequest? categoryUpdateRequest)
        {
            if (categoryUpdateRequest == null) throw new ArgumentNullException(nameof(categoryUpdateRequest));

            ValidationHelper.ModelValidation(categoryUpdateRequest);

            var category = await _categoriesRepository.GetCategoryById(categoryUpdateRequest.CategoryId);


            if (category == null) throw new Exception("Given Category dosn't Exist");

            category.Name = categoryUpdateRequest.CategoryName;

            await _categoriesRepository.UpdateCategory(category);
            return category.ToCategoryResponse();



        }
    }
}

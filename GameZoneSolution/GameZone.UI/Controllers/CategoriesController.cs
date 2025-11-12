using GameZone.Core.DTO;
using GameZone.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace GameZone.UI.Controllers
{

    [Route("[Controller]")]
    public class CategoriesController : Controller
    {
        private readonly ICategoriesService _categoriesService;
        public CategoriesController(ICategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoriesService.GetAllCategories();
            return View(categories);
        }

        [HttpGet("[action]")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost("[action]")]
        public async Task<IActionResult>Create(CategoryAddRequest? categoryAddRequest)
        {
            if(categoryAddRequest is null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(categoryAddRequest);
            }
            await _categoriesService.AddCategory(categoryAddRequest);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("[action]/{id:guid}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var category =await _categoriesService.GetCategoryById(id);
            if(category is null)
            {
                return NotFound();
            }
            CategoryUpdateRequest categoryUpdateRequest = category.ToCategoryUpdateRequest();

            return View(categoryUpdateRequest);
        }

        [HttpPost("[action]/{id:guid}")]
        public async Task<IActionResult> Edit(CategoryUpdateRequest? categoryUpdateRequest)
        {
            if (categoryUpdateRequest is null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(categoryUpdateRequest);
            }
           

            await _categoriesService.UpdateCategory(categoryUpdateRequest);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("[action]/{id:guid}")]
        public async Task<IActionResult> Delete(Guid? id)
        {
            if(id is null)
            {
                return BadRequest();
            }
            var category =  await _categoriesService.GetCategoryById(id);
            if (category is null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpPost("[action]/{id:guid}")]
        public async Task<IActionResult> Delete(GameUpdateRequest gameUpdateRequest)
        {
            var result = await _categoriesService.GetCategoryById(gameUpdateRequest.Id);
           if(result is null)
            {
                return NotFound();
            }
            await _categoriesService.DeleteCategory(result.Id);

            return RedirectToAction(nameof(Index));
        }

    }
}

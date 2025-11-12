using GameZone.Core.Domain.Entities;
using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Infrastructure.Data.DBContext;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Infrastructure.Repositories
{
    public class CategoriesRepository : ICategoriesRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoriesRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Category> AddCategory(Category category)
        {
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
            return category;

        }

        public async Task<Category> UpdateCategory(Category category)
        {
            Category? matchingCategory = await _db.Categories.FirstOrDefaultAsync(temp => temp.Id == category.Id);

            if (matchingCategory == null) return category;

            matchingCategory.Name = category.Name;
            await _db.SaveChangesAsync();
            return matchingCategory;
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await _db.Categories.Include(g => g.games).AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<SelectListItem>> GetCategories()
        {
            return await _db.Categories.Select
     (c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).OrderBy(c => c.Text).AsNoTracking()
     .ToListAsync();
        }

        public async Task<Category?> GetCategoryById(Guid id)
        {

            return await _db.Categories.Include(x=>x.games).AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

        }

        public async Task<bool> DeleteCategory(Guid id)
        {
            Category? deleted = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (deleted is null) return false;

            _db.Categories.Remove(deleted);
            int x = _db.SaveChanges();
            return x > 0;
        }
    }
}

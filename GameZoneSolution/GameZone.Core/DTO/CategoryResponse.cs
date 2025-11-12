using GameZone.Core.Domain.Entities;

namespace GameZone.Core.DTO
{
    public class CategoryResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public ICollection<Game> games { get; set; } = new List<Game>();

        public CategoryUpdateRequest ToCategoryUpdateRequest()
        {
            return new CategoryUpdateRequest
            {
                CategoryId = Id,
                CategoryName = Name
            };
        }

    }


    public static class CategoryExtensions
    {
        public static CategoryResponse ToCategoryResponse(this Category category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                games = category.games
            };
        }

    }
}

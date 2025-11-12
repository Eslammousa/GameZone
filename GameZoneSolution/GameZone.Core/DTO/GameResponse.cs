using GameZone.Core.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Core.DTO
{
    public class GameResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Cover { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public Category category { get; set; } = null!;
        public ICollection<GameDevice> Devices { get; set; } = new List<GameDevice>();

        public bool IsFavorite { get; set; }

    }
    public static class GameExtensions
    {
        public static GameResponse ToGameResponse(this Game game)
        {
            return new GameResponse
            {
                Id = game.Id,
                Name = game.Name,
                Description = game.Description,
                CategoryId = game.CategoryId,
                category = game.category,
                Cover = game.Cover,
                Devices = game.Devices,

            };
        }
    }

    public static class GameUpdateExtensions
    {
        public static GameResponse ToGameUpdateResponse(this Game game)
        {
            return new GameResponse
            {
                Id = game.Id,
                Name = game.Name,
                Description = game.Description,
                CategoryId = game.CategoryId,
                category = game.category,
                Cover = game.Cover,
                Devices = game.Devices
            };
        }
    }

}

using GameZone.Core.Domain.Entities;
using GameZone.Core.DTO;

namespace GameZone.Core.ServiceContracts
{
    public interface IFavoriteService
    {
        Task<bool> AddFavorite(Guid userId, Guid gameId);
        Task<bool> RemoveFavorite(Guid userId, Guid gameId);
        Task<IEnumerable<GameResponse>> GetUserFavoriteId(Guid userId);
        Task<bool> IsFavorite(Guid userId, Guid gameId);
        Task<bool> ToggleFavorite(Guid userId, Guid gameId);

        Task<IEnumerable<Favorite>> GetUserFavorites(Guid userId);

    }
}

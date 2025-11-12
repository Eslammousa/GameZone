using GameZone.Core.Domain.Entities;

namespace GameZone.Core.Domain.RepositoryContracts
{
    public interface IFavoriteRepository
    {
        Task<bool> AddFavorite(Guid userId, Guid gameId);
        Task<bool> RemoveFavorite(Guid userId, Guid gameId);
        Task<IEnumerable<Game>> GetFavoritesByUserId(Guid userId);
        Task<bool> IsFavorite(Guid userId, Guid gameId);
        Task<IEnumerable<Favorite>> GetUserFavorites(Guid userId);



    }
}

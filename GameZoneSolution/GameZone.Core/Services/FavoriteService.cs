using GameZone.Core.Domain.Entities;
using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Core.DTO;
using GameZone.Core.ServiceContracts;

namespace GameZone.Core.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository _favoriteRepository;
        public FavoriteService(IFavoriteRepository favoriteRepository)
        {
            _favoriteRepository = favoriteRepository;
        }

        public async Task<bool> AddFavorite(Guid userId, Guid gameId)
        {
          if(await _favoriteRepository.IsFavorite(userId, gameId)) return false;

            return await _favoriteRepository.AddFavorite(userId, gameId);

        }

        public async Task<IEnumerable<GameResponse>> GetUserFavoriteId(Guid userId)
        {
            var result = await _favoriteRepository.GetFavoritesByUserId(userId);
            return result.Select(x => x.ToGameResponse());
        }

        public async Task<bool> IsFavorite(Guid userId, Guid gameId)
        {
            return await _favoriteRepository.IsFavorite(userId, gameId);
        }

        public async Task<bool> RemoveFavorite(Guid userId, Guid gameId)
        {
            if(!await _favoriteRepository.IsFavorite(userId, gameId)) return false;
            return await _favoriteRepository.RemoveFavorite(userId, gameId);
        }

        public async Task<bool> ToggleFavorite(Guid userId, Guid gameId)
        {
            var isFav = await _favoriteRepository.IsFavorite(userId, gameId);

            if (isFav)
            {
                await _favoriteRepository.RemoveFavorite(userId, gameId);
                return false;
            }
            else
            {
                await _favoriteRepository.AddFavorite(userId, gameId);
                return true;
            }
        }

        public async Task<IEnumerable<Favorite>> GetUserFavorites(Guid userId)
        {
            return await _favoriteRepository.GetUserFavorites(userId);
        }
    }
}

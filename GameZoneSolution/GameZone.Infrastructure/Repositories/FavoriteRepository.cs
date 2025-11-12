using GameZone.Core.Domain.Entities;
using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Infrastructure.Data.DBContext;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Infrastructure.Repositories
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly ApplicationDbContext _db;
        public FavoriteRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<bool> AddFavorite(Guid userId, Guid gameId)
        {
            var favorite = new Favorite { UserId = userId, GameId = gameId };
            await _db.Favorites.AddAsync(favorite);
            int number = await _db.SaveChangesAsync();
            return number > 0;

        }

        public async Task<IEnumerable<Game>> GetFavoritesByUserId(Guid userId)
        {
            return await _db.Favorites
                .Where(f => f.UserId == userId)
                .Include(f => f.Game)
                .Select(f => f.Game).ToListAsync();


        }

        public Task<bool> IsFavorite(Guid userId, Guid gameId)
        {
            return _db.Favorites.AnyAsync(f => f.UserId == userId && f.GameId == gameId);
        }

        public async Task<bool> RemoveFavorite(Guid userId, Guid gameId)
        {
            _db.Favorites.Remove(new Favorite { UserId = userId, GameId = gameId });
            int a = await _db.SaveChangesAsync();
            return a > 0;
        }

        public async Task<IEnumerable<Favorite>> GetUserFavorites(Guid userId)
        {
            return await _db.Favorites
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }
    }
}

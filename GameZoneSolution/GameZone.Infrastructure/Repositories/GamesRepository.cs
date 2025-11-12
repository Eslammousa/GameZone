using GameZone.Core.Domain.Entities;
using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Infrastructure.Data.DBContext;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Infrastructure.Repositories
{
    public class GamesRepository : IGamesRepository
    {
        private readonly ApplicationDbContext _db;



        public GamesRepository(ApplicationDbContext db)
        {
            _db = db;

        }
        public async Task<Game?> AddGame(Game? game)
        {
            if (game == null)
            {
                return null;
            }
            await _db.Games.AddAsync(game);
            await _db.SaveChangesAsync();
            return game;
        }

        public async Task<bool> DeleteGame(Guid id)
        {
           
              _db.Games.RemoveRange(_db.Games.Where(temp => temp.Id == id));
            int rowsDeleted = await _db.SaveChangesAsync();

            return rowsDeleted > 0;
        }

        public async Task<IEnumerable<Game>> GetAllGame()
        {
            return await _db.Games.Include(g => g.category).Include(g => g.Devices).ThenInclude(d => d.Device).AsNoTracking().ToListAsync();
        }

        public async Task<Game?> GetGameById(Guid? gameId)
        {
            if (gameId == null || gameId == Guid.Empty)
            {
                return null;
            }
            return await _db.Games.Include(g => g.category).Include(g => g.Devices).ThenInclude(d => d.Device)
         .AsNoTracking().FirstOrDefaultAsync(g => g.Id == gameId);
        }

        public async Task<Game?> UpdateGame(Game game)
        {

            var existingGame = await _db.Games.Include(g => g.Devices).FirstOrDefaultAsync(g => g.Id == game.Id);

            if (existingGame == null) return null;

            existingGame.Name = game.Name;
            existingGame.Description = game.Description;
            existingGame.CategoryId = game.CategoryId;
            existingGame.Cover = game.Cover;
            existingGame.Devices = game.Devices;

            await _db.SaveChangesAsync();
            return existingGame;
        }
    }
}

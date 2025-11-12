using GameZone.Core.Domain.Entities;

namespace GameZone.Core.Domain.RepositoryContracts
{
    public interface IGamesRepository
    {
        Task<Game?> AddGame(Game? game);

        Task<IEnumerable<Game>> GetAllGame();

        Task<Game?> GetGameById(Guid? id);

        Task<Game?> UpdateGame(Game game);

        Task<bool> DeleteGame(Guid id);



    }
}


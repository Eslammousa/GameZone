using GameZone.Core.Domain.Entities;
using GameZone.Core.DTO;

namespace GameZone.Core.ServiceContracts
{
    public interface IGamesService
    {
        /// <summary>
        /// Get All Games 
        /// </summary>
        /// <returns>All the Games </returns>
        Task<IEnumerable<GameResponse>> GetAllGames();

        /// <summary>
        /// this method adds a new game to the system
        /// </summary>
        /// <param name="gameAddRequest"></param>
        /// <returns></returns>
        Task<GameResponse> AddGame(GameAddRequest? gameAddRequest);


        /// <summary>
        /// This method Take a game id and returns the game details
        /// </summary>
        /// <param name="id"></param>
        /// <returns>the game Details </returns>
        Task<GameResponse?> GetGameById(Guid? id);

        Task<GameResponse?> UpdateGame(GameUpdateRequest gameUpdateRequest);

        Task<bool> DeleteGame(Guid? id);


    }
}

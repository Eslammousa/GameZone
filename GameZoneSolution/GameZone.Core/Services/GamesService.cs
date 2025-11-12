using GameZone.Core.Domain.Entities;
using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Core.DTO;
using GameZone.Core.ServiceContracts;
using GameZone.Settings;
using Microsoft.AspNetCore.Hosting;
using Services.Helpers;



namespace GameZone.Core.Services
{
    public class GamesService : IGamesService
    {
        private readonly IGamesRepository _gamesRepository;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly string _ImagePath;
        public GamesService(IGamesRepository gamesRepository, IHostingEnvironment hostingEnvironment)
        {
            _gamesRepository = gamesRepository;
            _hostingEnvironment = hostingEnvironment;
            _ImagePath = $"{_hostingEnvironment.WebRootPath}{FileSettings.ImagesPath}";
        }

        public async Task<GameResponse> AddGame(GameAddRequest? gameAddRequest)
        {
            if (gameAddRequest == null)
            {
                throw new ArgumentNullException(nameof(gameAddRequest));
            }
            ValidationHelper.ModelValidation(gameAddRequest);


            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(gameAddRequest.Cover.FileName)}";
            var path = Path.Combine(_ImagePath, coverName);
            using var stram = File.Create(path);
            await gameAddRequest.Cover.CopyToAsync(stram);

            Game game = gameAddRequest.ToGame();
            game.Id = Guid.NewGuid();
            game.Cover = coverName;

            await _gamesRepository.AddGame(game);
            return game.ToGameResponse();

        }

        public async Task<bool> DeleteGame(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id));
            }
            if (await _gamesRepository.GetGameById(id.Value) is null) return false;

            return await _gamesRepository.DeleteGame(id.Value);
        }

        public async Task<IEnumerable<GameResponse>> GetAllGames()
        {
            var games = await _gamesRepository.GetAllGame();
            
            return games.Select(g => g.ToGameResponse()).ToList();
        }

        public async Task<GameResponse?> GetGameById(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id));
            }

            var game = await _gamesRepository.GetGameById(id.Value);
            return game?.ToGameResponse();
        }

        public async Task<GameResponse?> UpdateGame(GameUpdateRequest gameUpdateRequest)
        {
            if (gameUpdateRequest == null) throw new ArgumentNullException(nameof(gameUpdateRequest));

            ValidationHelper.ModelValidation(gameUpdateRequest);

            var existingGame = await _gamesRepository.GetGameById(gameUpdateRequest.Id);

            if (existingGame == null) return null;

            // تحديث البيانات
            existingGame.Name = gameUpdateRequest.Name;
            existingGame.Description = gameUpdateRequest.Description;
            existingGame.CategoryId = gameUpdateRequest.CategoryId;

            // معالجة الصورة
            if (gameUpdateRequest.Cover != null)
            {
                var coverName = $"{Guid.NewGuid()}{Path.GetExtension(gameUpdateRequest.Cover.FileName)}";
                var path = Path.Combine(_ImagePath, coverName);
                using var stream = File.Create(path);
                await gameUpdateRequest.Cover.CopyToAsync(stream);

                existingGame.Cover = coverName;
            }
            else
            {
                existingGame.Cover = gameUpdateRequest.ExistingCover ?? existingGame.Cover;
            }

            // تحديث الأجهزة
            existingGame.Devices = gameUpdateRequest.SelectedDevices.Select(d => new GameDevice
            {
                DeviceId = d,
                GameId = existingGame.Id
            }).ToList();

            var updatedGame = await _gamesRepository.UpdateGame(existingGame);

            return updatedGame?.ToGameUpdateResponse();
        }
    }
}

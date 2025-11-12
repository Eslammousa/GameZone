using GameZone.Core.DTO;
using GameZone.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace GameZone.UI.Controllers
{
    [Route("[Controller]")]
    public class GamesController : Controller
    {
        private readonly IGamesService _gamesService;
        private readonly ICategoriesService _categoriesService;
        private readonly IDevicesService _devicesService;
        public GamesController(IGamesService gamesService, ICategoriesService categoriesService, IDevicesService devicesService)
        {
            _gamesService = gamesService;
            _categoriesService = categoriesService;
            _devicesService = devicesService;
        }

        
        [HttpGet("[action]")]
        public async Task<IActionResult> Index()
        {
            var games =await _gamesService.GetAllGames();
            return View(games);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Create()
        {
            GameAddRequest gameAddRequest = new()
            {
                Categories = await _categoriesService.GetCategories(),
                Devices = await _devicesService.GetAllDevices()
            };

            return View(gameAddRequest);
        }

        
        [HttpPost("[action]")]
        public async Task<IActionResult> Create(GameAddRequest? gameAddRequest)
        {
            if (gameAddRequest == null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid) // check for validation in the model if any validation fails ?
                                     // return to the view with the model so that user can correct the errors
            {
                gameAddRequest.Categories =await _categoriesService.GetCategories();
                gameAddRequest.Devices =await _devicesService.GetAllDevices();
                return View(gameAddRequest);
            }
            await _gamesService.AddGame(gameAddRequest);
            return RedirectToAction(nameof(Index));

        }


        [HttpGet("[action]/{id:guid}")]
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return BadRequest("Invalid Game Id");
            }
            var game = await _gamesService.GetGameById(id);
            if (game == null)
            {
                return NotFound();
            }
            return View(game);

        }


        [HttpGet("[action]/{id:guid}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var game = await _gamesService.GetGameById(id);
            if (game == null)
                return NotFound();

            var model = new GameUpdateRequest
            {
                Id = game.Id,
                Name = game.Name,
                Description = game.Description,
                CategoryId = game.CategoryId,
                ExistingCover = game.Cover,
                SelectedDevices = game.Devices.Select(d => d.DeviceId).ToList(),
                Categories = await _categoriesService.GetCategories(),
                Devices = await _devicesService.GetAllDevices()
            };

            return View(model);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Edit(GameUpdateRequest request)
        {
            if (!ModelState.IsValid)
            {
                request.Categories =await _categoriesService.GetCategories();
                request.Devices = await _devicesService.GetAllDevices();
                return View(request);
            }

            var result = await _gamesService.UpdateGame(request);

            if (result == null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("[action]/{id:guid}")]
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return BadRequest("Invalid Game Id");
            }
            var game = await _gamesService.GetGameById(id);
            if (game == null)
            {
                return RedirectToAction("Index");
            }
            return View(game);
        }

        [HttpPost("[action]/{id:guid}")]
        public async Task<IActionResult> Delete(GameResponse game)
        {
            if (game is null)
            {
                return RedirectToAction("Index");
            }
            var GameDeleted = await _gamesService.GetGameById(game.Id);
            if (GameDeleted == null)
            {
                return RedirectToAction("Index");
            }
            await _gamesService.DeleteGame(game.Id);

            return RedirectToAction("Index");




        }
    }
}

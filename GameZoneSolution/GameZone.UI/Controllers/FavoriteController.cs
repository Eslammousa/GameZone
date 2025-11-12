using GameZone.Core.Domain.IdentityEntities;
using GameZone.Core.ServiceContracts;
using GameZone.Core.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GameZone.UI.Controllers
{
    [Route("[Controller]")]
    public class FavoriteController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFavoriteService _favoriteService;
        public FavoriteController(UserManager<ApplicationUser> userManager, IFavoriteService favoriteService)
        {
            _userManager = userManager;
            _favoriteService = favoriteService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var favorites = await _favoriteService.GetUserFavoriteId(user.Id);
            return View(favorites);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Add(Guid gameId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");


            await _favoriteService.AddFavorite(user.Id, gameId);
            return RedirectToAction("Index", "Games");
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Remove(Guid gameId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            await _favoriteService.RemoveFavorite(user.Id, gameId);
            return RedirectToAction("Index", "Games");
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ToggleFavorite(Guid gameId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            bool isFavorite = await _favoriteService.ToggleFavorite(user.Id, gameId);
            return Json(new { isFavorite });
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetUserFavorites()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var favorites = await _favoriteService.GetUserFavorites(user.Id);
            return Json(favorites.Select(f => f.GameId));
        }


    }
}

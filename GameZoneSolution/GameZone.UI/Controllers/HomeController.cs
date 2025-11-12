using GameZone.Core.DTO;
using GameZone.Core.ServiceContracts;
using GameZone.Core.Services;
using GameZone.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GameZone.UI.Controllers
{
    [Route("[Controller]")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IGamesService _gamesService;

        public HomeController(ILogger<HomeController> logger , IGamesService gamesService)
        {
            _logger = logger;
            _gamesService = gamesService;
        }

        [Route("/")]      
        [HttpGet("[action]")]
        public async Task<IActionResult> Index()
        {
            var games =await _gamesService.GetAllGames();
            return View(games);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        [Route("[action]")]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

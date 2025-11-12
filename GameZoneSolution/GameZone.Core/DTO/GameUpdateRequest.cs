using GameZone.Core.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GameZone.Core.DTO
{
    public class GameUpdateRequest
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Please write the name of the game")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Please write the description")]
        public string Description { get; set; } = null!;

        // اختيارية في التعديل
        public IFormFile? Cover { get; set; }

        public string? ExistingCover { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        public Guid CategoryId { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

        public List<Guid> SelectedDevices { get; set; } = new();

        public IEnumerable<SelectListItem> Devices { get; set; } = Enumerable.Empty<SelectListItem>();


        /// <summary>
        /// Converts the GameAddRequest DTO to a object of Game entity.
        /// </summary>
        /// <returns>Object Game </returns>
        public Game ToGame()
        {
            return new Game
            {
                Id = Id,
                Name = Name,
                Description = Description,
                CategoryId = CategoryId,

                Devices = SelectedDevices.Select(deviceId => new GameDevice
                {
                    DeviceId = deviceId
                }).ToList(),



            };
        }
    }
}


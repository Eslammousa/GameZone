using GameZone.Attributes;
using GameZone.Core.Domain.Entities;
using GameZone.Core.Helpers.Attributes;
using GameZone.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GameZone.Core.DTO
{
    public class GameAddRequest
    {
        [Required(ErrorMessage = "Please write the name of the game")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Please write the description")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Please select a cover image")]

        [AllowedExtenstions(FileSettings.AllowedExtensions), MaxFileSize(FileSettings.MaxFileSizeInBytes)]
        public IFormFile Cover { get; set; } = null!;

        [Required(ErrorMessage = "Please Select a Category")]
        public Guid CategoryId { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
        public List<Guid> SelectedDevices { get; set; } = default!;
        public IEnumerable<SelectListItem> Devices { get; set; } = Enumerable.Empty<SelectListItem>();


        /// <summary>
        /// Converts the GameAddRequest DTO to a object of Game entity.
        /// </summary>
        /// <returns>Object Game </returns>
        public Game ToGame()
        {
            return new Game
            {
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

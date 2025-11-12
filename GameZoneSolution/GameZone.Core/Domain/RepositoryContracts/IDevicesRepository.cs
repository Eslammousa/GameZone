using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Core.Domain.RepositoryContracts
{
    public interface IDevicesRepository
    {
        Task<IEnumerable<SelectListItem>> GetAllDevices();
    }
}

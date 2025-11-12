using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Core.ServiceContracts
{
    public interface IDevicesService
    {
        Task<IEnumerable<SelectListItem>> GetAllDevices();
    }
}

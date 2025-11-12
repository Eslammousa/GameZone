using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Core.Services
{
    public class DevicesService : IDevicesService
    {
        private readonly IDevicesRepository _devicesRepository;
        public DevicesService(IDevicesRepository devicesRepository) { _devicesRepository = devicesRepository; }
        public async Task<IEnumerable<SelectListItem>> GetAllDevices()
        {
            return await _devicesRepository.GetAllDevices();
        }
    }
}

using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Infrastructure.Data.DBContext;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Infrastructure.Repositories
{
    public class DevicesRepository : IDevicesRepository
    {
        public readonly ApplicationDbContext _db;
        public DevicesRepository(ApplicationDbContext db) { _db = db; }
        public async Task<IEnumerable<SelectListItem>> GetAllDevices()
        {
            return await _db.Devices.Select
     (c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).OrderBy(c => c.Text).AsNoTracking()
     .ToListAsync();
        }
    }
}

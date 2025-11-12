using GameZone.Core.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace GameZone.Core.Domain.IdentityEntities
{
    /// <summary>
    /// this is the Calss that represents the User and Contain User Info 
    /// By default it contains Id , Email , UserName , PhoneNumber , PasswordHash 
    /// </summary>
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? PersonName { get; set; }

        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    }
}

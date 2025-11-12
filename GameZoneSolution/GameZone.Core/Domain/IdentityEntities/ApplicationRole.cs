using Microsoft.AspNetCore.Identity;

namespace GameZone.Core.Domain.IdentityEntities
{
    /// <summary>
    /// this is the Calss that represents the Role of User and Contain type of User 
    /// Role of User such ( customer user - administrator  user - manager user )
    /// </summary>
    public class ApplicationRole : IdentityRole<Guid>
    {
    }
}

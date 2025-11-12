using GameZone.Core.Domain.IdentityEntities;

namespace GameZone.Core.Domain.Entities
{
    public class Favorite
    {
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public Guid GameId { get; set; }
        public Game Game { get; set; } = null!;


        public DateTime AddedOn { get; set; } = DateTime.UtcNow;
    }
}

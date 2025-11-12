namespace GameZone.Core.Domain.Entities
{
    public class Game : BaseEntity
    {
        public string Description { get; set; } = null!;
        public string Cover { get; set; } = null!;

        /// <summary>
        /// One-to-Many relationship: One Game have one Category , One Category can have many Games
        /// </summary>
        public Guid CategoryId { get; set; }
        public Category category { get; set; } = null!;


        /// <summary>
        /// Many-to-Many relationship: One Game can have many Devices, One Device can have many Games
        /// </summary>
        public ICollection<GameDevice> Devices { get; set; } = new List<GameDevice>();

        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();


    }
}

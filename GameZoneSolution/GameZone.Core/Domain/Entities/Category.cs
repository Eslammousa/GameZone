namespace GameZone.Core.Domain.Entities
{
    public class Category : BaseEntity
    {
        /// <summary>
        /// One-to-Many relationship: One Game have one Category , One Category can have many Games
        /// </summary>
        public ICollection<Game>games { get; set; } = new List<Game>();


    } 
}

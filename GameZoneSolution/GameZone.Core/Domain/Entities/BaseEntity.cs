namespace GameZone.Core.Domain.Entities
{
    public class BaseEntity
    {

        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }
}

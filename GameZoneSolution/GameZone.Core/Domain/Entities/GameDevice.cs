namespace GameZone.Core.Domain.Entities
{
    public class GameDevice
    {
        /// <summary>
        /// this Class Contain a Composite Primary Key 
        /// Because the relationship is Many-Many between the game and the device 
        /// </summary>
        public Guid GameId { get; set; }
        public Game Game { get; set; } = null!;
        public Guid DeviceId { get; set; }
        public Device Device { get; set; } = null!;
    }
}

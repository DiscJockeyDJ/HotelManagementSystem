using Domain.Entities.Base;

namespace Domain.Entities
{
    /// <summary>
    /// The DB class for the Hotel.
    /// </summary>
    public class Hotel : Entity
    {
        /// <summary>
        /// The name of the Hotel.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// A collection of <see cref="Room"/>
        /// </summary>
        public ICollection<Room> Rooms { get; set; } = [];
    }
}

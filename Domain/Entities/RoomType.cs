using Domain.Entities.Base;
using Domain.Enums;

namespace Domain.Entities
{
    /// <summary>
    /// The DB class for the Room type.
    /// </summary>
    public class RoomType : Entity
    {
        /// <summary>
        /// The Type of the Room.
        /// </summary>
        public RoomCategory Type { get; set; } = RoomCategory.Single;

        /// <summary>
        /// The max number of guests
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// The Collection of Room.
        /// </summary>
        public ICollection<Room> Rooms { get; set; } = [];
    }
}

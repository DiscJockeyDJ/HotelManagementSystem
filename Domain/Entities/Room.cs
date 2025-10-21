using Domain.Entities.Base;

namespace Domain.Entities
{
    /// <summary>
    /// The DB class for the Room.
    /// </summary>
    public class Room : Entity
    {
        /// <summary>
        /// A collection of <see cref="Booking"/>.
        /// </summary>
        public ICollection<Booking> Bookings { get; set; } = [];

        /// <summary>
        /// The Hotel details.
        /// </summary>
        public Hotel Hotel { get; set; } = null!;

        /// <summary>
        /// The id of the Hotel.
        /// </summary>
        public int HotelId { get; set; }

        /// <summary>
        /// The room number.
        /// </summary>
        public string RoomNumber { get; set; } = string.Empty;

        /// <summary>
        /// The RoomType details.
        /// </summary>
        public RoomType RoomType { get; set; } = null!;

        /// <summary>
        /// The id of the RoomType.
        /// </summary>
        public int RoomTypeId { get; set; }
    }
}

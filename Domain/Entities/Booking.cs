using Domain.Entities.Base;
using Domain.Exceptions;

namespace Domain.Entities
{
    /// <summary>
    /// The DB class for the Booking.
    /// </summary>
    public class Booking : Entity
    {
        /// <summary>
        /// The booking reference identifier.
        /// </summary>
        public string BookingReference { get; set; } = string.Empty;

        /// <summary>
        /// The check-out date time of the Booking.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// The name of the guest.
        /// </summary>
        public string GuestName { get; set; } = string.Empty;

        /// <summary>
        /// The number of guests in the Booking.
        /// </summary>
        public int NumberOfGuests { get; set; }

        /// <summary>
        /// The Room details.
        /// </summary>
        public Room Room { get; set; } = null!;

        /// <summary>
        /// The id of the Room.
        /// </summary>
        public int RoomId { get; set; }

        /// <summary>
        /// The check-in date time of the Booking.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Factory method to create a new Booking while enforcing domain rules.
        /// </summary>
        /// <param name="guestName">The name of the guest.</param>
        /// <param name="numberOfGuests">The number of guest.</param>
        /// <param name="room">The Room details.</param>
        /// <param name="startDate">The check-in date time of the Booking.</param>
        /// <param name="endDate">The check-out date time of the Booking.</param>
        /// <returns>The <see cref="Booking"/> to create.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when:
        /// <list type="bullet">
        ///   <item><description>The number of guests exceeds the room capacity.</description></item>
        ///   <item><description>The start or end dates are invalid (e.g., end date before start date).</description></item>
        ///   <item><description>The room is not available for the entire stay duration.</description></item>
        /// </list>
        /// </exception>
        /// <exception cref="EntityNotFoundException">If the room or room type does not exist.</exception>
        /// <remarks>
        /// Ensures that the booking does not require guests to change rooms during their stay.
        /// </remarks>
        public static Booking Create(
            string guestName, int numberOfGuests, Room room, DateTime startDate, DateTime endDate)
        {
            if (room is null)
            {
                throw new EntityNotFoundException("Room does not exist.");
            }

            if (room.RoomType is null)
            {
                throw new EntityNotFoundException("Room type does not exist.");
            }

            if (numberOfGuests > room.RoomType.Capacity)
            {
                throw new InvalidOperationException("Number of guests exceeds room capacity.");
            }

            // Check that the room is fully available.
            if (room.Bookings.Any(b => !(b.EndDate <= startDate || b.StartDate >= endDate)))
            {
                throw new InvalidOperationException("Room is not available for the entire stay duration.");
            }

            if (startDate >= endDate)
            {
                throw new InvalidOperationException("End date must be after start date.");
            }

            var booking = new Booking
            {
                GuestName = guestName,
                NumberOfGuests = numberOfGuests,
                Room = room,
                RoomId = room.Id,
                StartDate = startDate,
                EndDate = endDate,
                BookingReference = Guid.NewGuid().ToString("N").ToUpper()
            };

            return booking;
        }
    }
}

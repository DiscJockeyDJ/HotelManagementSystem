using System.ComponentModel.DataAnnotations;

namespace DTOs.Inputs
{
    /// <summary>
    /// Represents the DTO for creating a booking.
    /// </summary>
    public class CreateBookingCommandDto
    {
        /// <summary>
        /// The name of the guest.
        /// </summary>
        [Required]
        public string GuestName { get; set; } = null!;

        /// <summary>
        /// Number of guests.
        /// </summary>
        [Required]
        public int NumberOfGuests { get; set; }

        /// <summary>
        /// The id of the Room.
        /// </summary>
        [Required]
        public int RoomId { get; set; }

        /// <summary>
        /// The check-in datetime of the booking.
        /// </summary>
        [Required]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// The check-out datetime of the booking.
        /// </summary>
        [Required]
        public DateTime EndDate { get; set; }
    }
}

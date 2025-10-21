namespace DTOs.Responses
{
    /// <summary>
    /// The response when querying the Booking.
    /// </summary>
    public class BookingResponseDto : IdResponseDto
    {
        /// <summary>
        /// The booking reference identifier.
        /// </summary>
        public string BookingReference { get; set; } = string.Empty;

        /// <summary>
        /// The check-in date time of the Booking.
        /// </summary>
        public DateTime StartDate { get; set; }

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
        /// The id of the Room.
        /// </summary>
        public int RoomId { get; set; }

        /// <summary>
        /// The room number.
        /// </summary>
        public string RoomNumber { get; set; } = string.Empty;

        /// <summary>
        /// The type of the Room.
        /// </summary>
        public string RoomType { get; set; } = string.Empty;

        /// <summary>
        /// The id of the Hotel.
        /// </summary>
        public int HotelId { get; set; }

        /// <summary>
        /// The name of the Hotel.
        /// </summary>
        public string HotelName { get; set; } = string.Empty;
    }
}

namespace DTOs.Responses
{
    /// <summary>
    /// The response when querying the Room.
    /// </summary>
    public class RoomResponseDto : IdResponseDto
    {
        /// <summary>
        /// A collection of <see cref="BookingResponseDto"/>.
        /// </summary>
        public IEnumerable<BookingResponseDto> Bookings { get; set; } = [];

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
        public RoomTypeResponseDto RoomType { get; set; } = null!;

        /// <summary>
        /// The id of the RoomType.
        /// </summary>
        public int RoomTypeId { get; set; }
    }
}

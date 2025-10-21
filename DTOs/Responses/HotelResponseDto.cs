namespace DTOs.Responses
{
    /// <summary>
    /// The response when querying the Hotel.
    /// </summary>
    public class HotelResponseDto: IdResponseDto
    {
        // <summary>
        /// The name of the Hotel.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// A collection of <see cref="RoomResponseDto"/>
        /// </summary>
        public IEnumerable<RoomResponseDto> Rooms { get; set; } = [];
    }
}

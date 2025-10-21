using DTOs.Responses.Enums;

namespace DTOs.Responses
{
    /// <summary>
    /// The response when querying the RoomType.
    /// </summary>
    public class RoomTypeResponseDto
    {
        /// <summary>
        /// The Type of the Room.
        /// </summary>
        public RoomCategory Type { get; set; } = RoomCategory.Single;

        /// <summary>
        /// The max number of guests
        /// </summary>
        public int Capacity { get; set; }
    }
}

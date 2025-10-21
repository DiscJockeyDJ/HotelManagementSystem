using Application.Models;
using DTOs.Responses;

namespace Application.Services.Interfaces
{
    /// <summary>
    /// Defines functionality to retrieve hotel and room details.
    /// </summary>
    public interface IHotelService
    {
        /// <summary>
        /// Get the available rooms in a Hotel.
        /// </summary>
        /// <param name="model">The <see cref="GetAvailableRoomsModel"/> details.</param>
        /// <returns>A list of <see cref="RoomResponseDto"/>.</returns>
        Task<List<RoomResponseDto>> GetAvailableRoomsAsync(GetAvailableRoomsModel model);

        /// <summary>
        /// Get the hotel by <paramref name="name"/>.
        /// </summary>
        /// <param name="name">The name of the hotel.</param>
        /// <returns>The <see cref="HotelResponseDto"/>.</returns>
        /// <exception cref="Domain.Exceptions.EntityNotFoundException">If the hotel could not be found.</exception>
        Task<HotelResponseDto> GetHotelByNameAsync(string name);
    }
}

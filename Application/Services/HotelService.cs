using Application.Models;
using Application.Services.Interfaces;
using Domain.Exceptions;
using Domain.Infrastructure.Repositories;
using DTOs.Responses;
using Mapster;

namespace Application.Services
{
    /// <summary>
    /// Provides functionality to retrieve hotel and room details.
    /// </summary>
    /// <param name="hotelRepository">The Hotel repository.</param>
    /// <param name="roomRepository">The Room repository.</param>
    public class HotelService(
        IHotelRepository hotelRepository,
        IRoomRepository roomRepository) : IHotelService
    {
        /// <summary>
        /// The Hotel repository.
        /// </summary>
        private readonly IHotelRepository _hotelRepository = hotelRepository;

        /// <summary>
        /// The Room repository.
        /// </summary>
        private readonly IRoomRepository _roomRepository = roomRepository;

        /// <inheritdoc/>
        public async Task<List<RoomResponseDto>> GetAvailableRoomsAsync(GetAvailableRoomsModel model)
        {
            var rooms =
                await _roomRepository.GetAvailableRooms(model.StartDate, model.EndDate, model.NumberOfGuests);

            // Convert to the DTO.
            var result = rooms.Adapt<List<RoomResponseDto>>();
            return result;
        }

        /// <inheritdoc/>
        public async Task<HotelResponseDto> GetHotelByNameAsync(string name)
        {
            var hotel = await _hotelRepository.GetByNameAsync(name)
                ?? throw new EntityNotFoundException("Hotel not found");

            // Convert to the DTO.
            var result = hotel.Adapt<HotelResponseDto>();
            return result;
        }
    }
}

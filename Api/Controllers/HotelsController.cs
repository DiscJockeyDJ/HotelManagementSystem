using Application.Models;
using Application.Services.Interfaces;
using DTOs.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    /// <summary>
    /// Handles hotel/room queries.
    /// </summary>
    /// <param name="hotelService">The Hotel service.</param>
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController(IHotelService hotelService) : ControllerBase
    {
        /// <summary>
        /// The Hotel service.
        /// </summary>
        private readonly IHotelService _hotelService = hotelService;

        /// <summary>
        /// Finds a hotel by its name.
        /// </summary>
        /// <returns>The Hotel details.</returns>
        /// <response code="200">Hotel details successfully retrieved.</response>
        /// <response code="404">Hotel not found.</response>
        [HttpGet("{name}")]
        public async Task<HotelResponseDto> GetHotelByName(string name)
        {
            var hotel = await _hotelService.GetHotelByNameAsync(name);
            return hotel;
        }

        /// <summary>
        /// Finds available rooms in a hotel between two dates for a given number of guests.
        /// </summary>
        [HttpGet("{hotelId}/available-rooms")]
        public async Task<List<RoomResponseDto>> GetAvailableRooms(
            int hotelId,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int guests)
        {
            // Convert the query parameters to the model.
            GetAvailableRoomsModel model = new(hotelId, startDate, endDate, guests);

            // Get the rooms.
            var rooms = await _hotelService.GetAvailableRoomsAsync(model);
            return rooms;
        }
    }
}

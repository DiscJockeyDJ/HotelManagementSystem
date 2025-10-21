namespace Api.Controllers
{
    using Domain.Entities;
    using DTOs.Responses;
    using Infrastructure.Persistence;
    using Mapster;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Handles seeding/resetting data for testing purposes.
    /// </summary>
    /// <param name="dbContext">The database context to perform the seeding/resetting.</param>
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController(HotelDbContext dbContext) : ControllerBase
    {
        /// <summary>
        /// The Hotel database context.
        /// </summary>
        private readonly HotelDbContext _dbContext = dbContext;

        /// <summary>
        /// Clears all data from the database.
        /// </summary>
        [HttpPost("reset")]
        public async Task<IActionResult> ResetDatabase()
        {
            await _dbContext.Database.EnsureDeletedAsync();
            await _dbContext.Database.EnsureCreatedAsync();
            return Ok("Database has been reset.");
        }

        /// <summary>
        /// Seeds default hotels, room types, and rooms.
        /// </summary>
        /// <returns>The hotel details.</returns>
        /// <response code="400">Database already contains data.</response>
        [HttpPost("seed")]
        public async Task<List<HotelResponseDto>> SeedDatabase()
        {
            if (_dbContext.Hotels.Any())
            {
                throw new InvalidOperationException("Database already contains data.");
            }

            var roomTypes = new[]
            {
            new RoomType { Type = Domain.Enums.RoomCategory.Single, Capacity = 1 },
            new RoomType { Type = Domain.Enums.RoomCategory.Double, Capacity = 2 },
            new RoomType { Type = Domain.Enums.RoomCategory.Deluxe, Capacity = 4 }
            };

            _dbContext.RoomTypes.AddRange(roomTypes);
            await _dbContext.SaveChangesAsync();

            // Seed multiple hotels
            var hotels = new[]
            {
            new Hotel { Name = "Holiday Inn Express" },
            new Hotel { Name = "Premier Inn" }
            };

            _dbContext.Hotels.AddRange(hotels);
            await _dbContext.SaveChangesAsync();

            // Retrieve the actual room types with IDs
            var singleRoomType = roomTypes.First(rt => rt.Type == Domain.Enums.RoomCategory.Single);
            var doubleRoomType = roomTypes.First(rt => rt.Type == Domain.Enums.RoomCategory.Double);
            var deluxeRoomType = roomTypes.First(rt => rt.Type == Domain.Enums.RoomCategory.Deluxe);

            // Each hotel gets 6 rooms (2 per room type)
            var rooms = new List<Room>();

            foreach (var hotel in hotels)
            {
                rooms.AddRange(
                [
                new Room { HotelId = hotel.Id, RoomTypeId = singleRoomType.Id, RoomNumber = "101" },
                new Room { HotelId = hotel.Id, RoomTypeId = singleRoomType.Id, RoomNumber = "102" },
                new Room { HotelId = hotel.Id, RoomTypeId = doubleRoomType.Id, RoomNumber = "201" },
                new Room { HotelId = hotel.Id, RoomTypeId = doubleRoomType.Id, RoomNumber = "202" },
                new Room { HotelId = hotel.Id, RoomTypeId = deluxeRoomType.Id, RoomNumber = "301" },
                new Room { HotelId = hotel.Id, RoomTypeId = deluxeRoomType.Id, RoomNumber = "302" }
            ]);
            }

            _dbContext.Rooms.AddRange(rooms);
            await _dbContext.SaveChangesAsync();

            var result = hotels.Adapt<List<HotelResponseDto>>();

            return result;
        }
    }
}

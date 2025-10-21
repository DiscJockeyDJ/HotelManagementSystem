using Domain.Entities;
using Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Handles the action required for the <see cref="Room"/>.
    /// </summary>
    /// <param name="dbContext">The DbContext for the Hotel Management.</param>
    public class RoomRepository(HotelDbContext dbContext) : IRoomRepository
    {
        /// <summary>
        /// The DbContext for the Hotel Management.
        /// </summary>
        private readonly HotelDbContext _dbContext = dbContext;

        /// <inheritdoc/>
        public async Task<List<Room>> GetAvailableRooms(
            DateTime start, DateTime end, int numGuests)
        {
            return await _dbContext.Rooms
                .Include(r => r.RoomType)
                .Include(r => r.Bookings)
                .Where(r => r.RoomType.Capacity >= numGuests &&
                r.Bookings.All(b => b.EndDate <= start || b.StartDate >= end))
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<Room?> GetByIdAsync(int roomId)
        {
            return await _dbContext.Rooms
                .Include(r => r.RoomType)
                .Include(r => r.Hotel)
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.Id == roomId);
        }
    }
}

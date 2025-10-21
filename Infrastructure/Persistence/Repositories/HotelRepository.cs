using Domain.Entities;
using Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Handles the action required for the <see cref="Hotel"/>.
    /// </summary>
    /// <param name="dbContext">The DbContext for the Hotel Management.</param>
    public class HotelRepository(HotelDbContext dbContext) : IHotelRepository
    {
        /// <summary>
        /// The DbContext for the Hotel Management.
        /// </summary>
        private readonly HotelDbContext _dbContext = dbContext;

        /// <inheritdoc/>
        public async Task<Hotel?> GetByNameAsync(string name)
        {
            return await _dbContext.Hotels
                .Include(h => h.Rooms)
                .ThenInclude(r => r.RoomType)
                .Include(h => h.Rooms)
                .ThenInclude(r => r.Bookings)
                .FirstOrDefaultAsync(h => h.Name == name);
        }
    }
}

using Domain.Entities;
using Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Handles the action required for the <see cref="Booking"/>.
    /// </summary>
    /// <param name="dbContext">The DbContext for the Hotel Management.</param>
    public class BookingRepository(HotelDbContext dbContext) : IBookingRepository
    {
        /// <summary>
        /// The DbContext for the Hotel Management.
        /// </summary>
        private readonly HotelDbContext _dbContext = dbContext;

        /// <inheritdoc/>
        public async Task<Booking> AddAsync(Booking booking)
        {
            var createdBooking = await _dbContext.AddAsync(booking);
            await _dbContext.SaveChangesAsync(); // persist immediately.
            return createdBooking.Entity;
        }

        /// <inheritdoc/>
        public async Task<Booking?> GetByReferenceAsync(string bookingReference)
        {
            return await _dbContext.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r.RoomType)
                .Include(b => b.Room.Hotel)
                .FirstOrDefaultAsync(b => b.BookingReference == bookingReference);
        }
    }
}

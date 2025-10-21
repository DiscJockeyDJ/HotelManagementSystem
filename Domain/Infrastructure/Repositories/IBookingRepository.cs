using Domain.Entities;

namespace Domain.Infrastructure.Repositories
{
    /// <summary>
    /// Defines the action required for the <see cref="Booking"/>.
    /// </summary>
    public interface IBookingRepository
    {
        /// <summary>
        /// Adds the <paramref name="booking"/>.
        /// </summary>
        /// <param name="booking">The <see cref="Booking"/> to add. </param>
        /// <returns>The added <see cref="Booking"/>.</returns>
        Task<Booking> AddAsync(Booking booking);

        /// <summary>
        /// Get the <see cref="Booking"/> using the <paramref name="bookingReference"/>.
        /// </summary>
        /// <param name="bookingReference">The booking reference id.</param>
        /// <returns>The <see cref="Booking"/>.</returns>
        Task<Booking?> GetByReferenceAsync(string bookingReference);
    }
}

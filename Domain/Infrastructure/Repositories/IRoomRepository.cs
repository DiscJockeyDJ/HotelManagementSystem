using Domain.Entities;

namespace Domain.Infrastructure.Repositories
{
    /// <summary>
    /// Defines the action required for the <see cref="Room"/>.
    /// </summary>
    public interface IRoomRepository
    {
        /// <summary>
        /// Get all the available rooms using the parameters provided.
        /// </summary>
        /// <param name="start">The check-in date time of the room.</param>
        /// <param name="end">The check-out date time of the room.</param>
        /// <param name="numGuests">The number of guests in the room.</param>
        /// <returns>A list of <see cref="Room"/>.</returns>
        Task<List<Room>> GetAvailableRooms(
            DateTime start, DateTime end, int numGuests);

        /// <summary>
        /// Get the <see cref="Room"/> by <paramref name="roomId"/>.
        /// </summary>
        /// <param name="roomId">The id of the <see cref="Room"/>.</param>
        /// <returns>The <see cref="Room"/>.</returns>
        Task<Room?> GetByIdAsync(int roomId);
    }
}

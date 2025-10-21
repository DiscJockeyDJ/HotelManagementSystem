using Domain.Entities;

namespace Domain.Infrastructure.Repositories
{
    /// <summary>
    /// Defines the action required for the <see cref="Hotel"/>.
    /// </summary>
    public interface IHotelRepository
    {
        /// <summary>
        /// Get the <see cref="Hotel"/> by <paramref name="name"/>.
        /// </summary>
        /// <param name="name">The name of the Hotel.</param>
        /// <returns>The <see cref="Hotel"/>.</returns>
        Task<Hotel?> GetByNameAsync(string name);
    }
}

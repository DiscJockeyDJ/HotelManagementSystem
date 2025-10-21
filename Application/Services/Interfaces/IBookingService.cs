using Application.Models;
using DTOs.Responses;

namespace Application.Services.Interfaces
{
    /// <summary>
    /// Defines functionality to manage hotel bookings,
    /// including creating bookings and retrieving booking details.
    /// </summary>
    public interface IBookingService
    {
        /// <summary>
        /// Book the room in a Hotel.
        /// </summary>
        /// <param name="model">The <see cref="CreateBookingModel"/> details.</param>
        /// <returns>The created <see cref="BookingResponseDto"/>.</returns>
        /// <exception cref="Domain.Exceptions.EntityNotFoundException">Thrown if the room does not exist.</exception>
        /// <exception cref="InvalidOperationException">Thrown if business rules are violated (e.g., guest count exceeds capacity).</exception>
        Task<BookingResponseDto> BookRoomAsync(CreateBookingModel model);

        /// <summary>
        /// Get the booking by <paramref name="bookingReference"/>
        /// </summary>
        /// <param name="bookingReference">The reference to the booking.</param>
        /// <returns>The <see cref="BookingResponseDto"/>.</returns>
        /// <exception cref="Domain.Exceptions.EntityNotFoundException">Thrown if the booking could not be found.</exception>
        Task<BookingResponseDto> GetBookingByReferenceAsync(string bookingReference);
    }
}

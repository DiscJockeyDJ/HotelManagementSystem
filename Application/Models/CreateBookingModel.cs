namespace Application.Models
{
    /// <summary>
    /// Represents the model to create a booking.
    /// </summary>
    /// <param name="GuestName">The name of the guest.</param>
    /// <param name="NumberOfGuests">The number of guests.</param>
    /// <param name="RoomId">The id of the Room.</param>
    /// <param name="StartDate">The check-in date time of the Booking.</param>
    /// <param name="EndDate">The check-out date time of the Booking.</param>
    public record CreateBookingModel(
        string GuestName,
        int NumberOfGuests,
        int RoomId,
        DateTime StartDate,
        DateTime EndDate
        );
}

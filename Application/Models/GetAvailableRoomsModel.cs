namespace Application.Models
{
    /// <summary>
    /// Represents the model to get the available rooms.
    /// </summary>
    /// <param name="HotelId">The id of the Hotel.</param>
    /// <param name="StartDate">The check-in date time of the Room.</param>
    /// <param name="EndDate">The check-out date time of the Room.</param>
    /// <param name="NumberOfGuests">The number of guests.</param>
    public record GetAvailableRoomsModel(
        int HotelId, 
        DateTime StartDate, 
        DateTime EndDate, 
        int NumberOfGuests)
    {
    }
}

using Domain.Entities;
using DTOs.Responses;
using Mapster;

namespace Application.Mappings;

/// <summary>
/// Configures all Mapster mappings used in the application.
/// </summary>
public static class MappingConfig
{
    /// <summary>
    /// Registers all Mapster mappings for the application.
    /// </summary>
    public static void RegisterMappings()
    {
        // --- Booking -> BookingResponseDto ---
        TypeAdapterConfig<Booking, BookingResponseDto>.NewConfig()
            .Map(dest => dest.HotelId, src => src.Room.Hotel.Id)
            .Map(dest => dest.HotelName, src => src.Room.Hotel.Name)
            .Map(dest => dest.RoomId, src => src.Room.Id)
            .Map(dest => dest.RoomNumber, src => src.Room.RoomNumber)
            .Map(dest => dest.RoomType, src => src.Room.RoomType.Type.ToString());

        // --- Room -> RoomResponseDto ---
        TypeAdapterConfig<Room, RoomResponseDto>.NewConfig()
            .Map(dest => dest.HotelId, src => src.Hotel.Id)
            .Map(dest => dest.RoomTypeId, src => src.RoomType.Id)
            .Map(dest => dest.RoomType, src => src.RoomType.Adapt<RoomTypeResponseDto>())
            .Map(dest => dest.Bookings, src => src.Bookings.Adapt<IEnumerable<BookingResponseDto>>());

        // --- Hotel -> HotelResponseDto ---
        TypeAdapterConfig<Hotel, HotelResponseDto>.NewConfig()
            .Map(dest => dest.Rooms, src => src.Rooms.Adapt<IEnumerable<RoomResponseDto>>());

        // --- RoomType -> RoomTypeResponseDto ---
        TypeAdapterConfig<RoomType, RoomTypeResponseDto>.NewConfig();

    }
}

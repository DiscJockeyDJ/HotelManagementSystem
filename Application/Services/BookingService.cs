using Application.Models;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Infrastructure.Repositories;
using DTOs.Responses;
using Mapster;

namespace Application.Services
{
    /// <summary>
    /// Provides functionality to retrieve hotel and room details.
    /// enforces domain rules, and returns DTOs suitable for API responses.
    /// </summary>
    /// <param name="bookingRepository">The Booking repository.</param>
    /// <param name="roomRepository">The Room repository.</param>
    public class BookingService(
        IBookingRepository bookingRepository,
        IRoomRepository roomRepository)
        : IBookingService
    {
        /// <summary>
        /// The Room repository.
        /// </summary>
        private readonly IRoomRepository _roomRepository = roomRepository;

        /// <summary>
        /// The Booking repository.
        /// </summary>
        private readonly IBookingRepository _bookingRepository = bookingRepository;

        /// <inheritdoc/>
        public async Task<BookingResponseDto> BookRoomAsync(CreateBookingModel model)
        {
            var room = await _roomRepository.GetByIdAsync(model.RoomId)
                ?? throw new EntityNotFoundException("Room not found");

            // Domain entity enforces business rules.
            var booking = Booking.Create(
                model.GuestName,
                model.NumberOfGuests,
                room,
                model.StartDate,
                model.EndDate
                );

            var createdBooking = await _bookingRepository.AddAsync(booking);

            // Convert to the DTO.
            var result = createdBooking.Adapt<BookingResponseDto>();
            return result;
        }

        /// <inheritdoc/>
        public async Task<BookingResponseDto> GetBookingByReferenceAsync(string bookingReference)
        {
            var bookingByReference = await _bookingRepository.GetByReferenceAsync(bookingReference)
                ?? throw new EntityNotFoundException($"Booking with reference '{bookingReference}' not found.");

            // Convert to the DTO.
            var result = bookingByReference.Adapt<BookingResponseDto>();
            return result;
        }
    }
}

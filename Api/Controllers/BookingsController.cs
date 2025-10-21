using Application.Models;
using Application.Services.Interfaces;
using DTOs.Inputs;
using DTOs.Responses;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Api.Controllers
{
    /// <summary>
    /// Handles hotel booking operations.
    /// </summary>
    /// <param name="bookingService">The Booking service.</param>
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController(IBookingService bookingService) : ControllerBase
    {
        /// <summary>
        /// The Booking service.
        /// </summary>
        private readonly IBookingService _bookingService = bookingService;

        /// <summary>
        /// Books a room
        /// </summary>
        /// <param name="request">The request needed to create a booking.</param>
        /// <returns>The created booking details.</returns>
        /// <response code="200">Booking successfully created.</response>
        /// <response code="400">Business rules violated.</response>
        /// <response code="404">Room not found.</response>
        [HttpPost]
        public async Task<BookingResponseDto> BookRoom(
            [FromBody] CreateBookingCommandDto request)
        {
            var createModel = request.Adapt<CreateBookingModel>();
            var bookingResult = await _bookingService.BookRoomAsync(createModel);
            return bookingResult;
        }

        /// <summary>
        /// Get the booking details by booking reference.
        /// </summary>
        /// <param name="bookingReference">The booking reference to search.</param>
        /// <returns>The booking details.</returns>
        /// <response code="200">Booking successfully retrieved.</response>        
        /// <response code="404">Booking not found.</response>
        [HttpGet("{bookingReference}")]
        public async Task<BookingResponseDto> GetBookingByReference([Required] string bookingReference)
        {
            var booking = await _bookingService.GetBookingByReferenceAsync(bookingReference);
            return booking;
        }
    }
}

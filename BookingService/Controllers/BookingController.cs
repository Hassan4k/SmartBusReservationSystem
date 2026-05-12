using Microsoft.AspNetCore.Mvc;
using BookingService.DTOs;
using BookingService.Models;
using BookingService.Repositories;

namespace BookingService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingController(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        [HttpPost("book")]
        public async Task<IActionResult> BookSeat(BookingDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request");

            var booking = new Booking
            {
                BusId = dto.BusId,
                UserId = dto.UserId,
                SeatNumber = dto.SeatNumber
            };

            var result = await _bookingRepository.BookSeatAsync(booking);

            if (result.Contains("failed") || result.Contains("already"))
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _bookingRepository.GetAllBookingsAsync();
            return Ok(bookings);
        }
    }
}
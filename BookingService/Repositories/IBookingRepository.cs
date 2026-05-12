using BookingService.Models;

namespace BookingService.Repositories
{
    public interface IBookingRepository
    {
        Task<string> BookSeatAsync(Booking booking);
        Task<List<Booking>> GetAllBookingsAsync();
    }
}
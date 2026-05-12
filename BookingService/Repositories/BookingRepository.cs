using BookingService.Data;
using BookingService.Models;
using BookingService.Services;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly AppDbContext _context;
        private readonly PaymentServiceClient _paymentClient;
        private readonly NotificationServiceClient _notificationClient;

        public BookingRepository(
            AppDbContext context,
            PaymentServiceClient paymentClient,
            NotificationServiceClient notificationClient)
        {
            _context = context;
            _paymentClient = paymentClient;
            _notificationClient = notificationClient;
        }

        public async Task<string> BookSeatAsync(Booking booking)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // ✅ Check if seat already booked
                var exists = await _context.Bookings
                    .AnyAsync(b => b.BusId == booking.BusId && b.SeatNumber == booking.SeatNumber);

                if (exists)
                {
                    return "Seat already booked";
                }

                // 💳 PAYMENT CALL
                bool paymentSuccess = await _paymentClient.ProcessPayment(
                    booking.Id,   // use real booking id
                    1500          // fixed amount (you can make dynamic later)
                );

                if (!paymentSuccess)
                {
                    return "Payment failed. Booking not completed.";
                }

                // ✅ SAVE BOOKING
                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                // 📩 SEND NOTIFICATION
                await _notificationClient.SendNotification(
                    booking.UserId,
                    "Your booking is confirmed!"
                );

                // ✅ COMMIT TRANSACTION
                await transaction.CommitAsync();

                return "Booking confirmed + Notification sent";
            }
            catch (Exception ex)
            {
                // ❌ ROLLBACK IF ERROR
                await transaction.RollbackAsync();

                // 🔥 SHOW REAL ERROR (VERY IMPORTANT)
                Console.WriteLine("🔥 ERROR: " + ex.Message);
                Console.WriteLine("🔥 STACK: " + ex.StackTrace);

                return "ERROR: " + ex.Message;
            }
        }

        public async Task<List<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings.ToListAsync();
        }
    }
}
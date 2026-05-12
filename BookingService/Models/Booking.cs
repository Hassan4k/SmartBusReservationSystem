namespace BookingService.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int BusId { get; set; }     

        public int UserId { get; set; }    

        public int SeatNumber { get; set; }

        public DateTime BookingTime { get; set; } = DateTime.Now;
    }
}
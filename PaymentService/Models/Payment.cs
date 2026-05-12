namespace PaymentService.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public double Amount { get; set; }

        public string Status { get; set; } = "Success"; // default

        public DateTime PaymentTime { get; set; }
    }
}
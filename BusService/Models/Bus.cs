namespace BusService.Models
{
    public class Bus
    {
        public int Id { get; set; }

        public string? BusName { get; set; }

        public string? FromCity { get; set; }

        public string? ToCity { get; set; }

        public int TotalSeats { get; set; }
    }
}
namespace BusService.DTOs
{
    public class BusDto
    {
        public string? BusName { get; set; }
        public string? FromCity { get; set; }
        public string? ToCity { get; set; }

        public int TotalSeats { get; set; }
    }
}
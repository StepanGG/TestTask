namespace Domain.Models
{
    public class Booking
    {
        public Guid Id { get; set; }
        public Guid RoomId { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public List<Guid> ServiceIds { get; set; } = new();
        public decimal TotalPrice { get; set; }
    }
}

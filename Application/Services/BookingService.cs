using Application.Abstract;
using Domain.Models;

namespace Application.Services
{
    public class BookingService
    {
        private readonly IConferenceRepository _repo;
        private readonly PricingService _pricing;

        public BookingService(IConferenceRepository repo, PricingService pricing)
        {
            _repo = repo;
            _pricing = pricing;
        }

        public bool IsAvailable(Guid roomId, DateTime start, DateTime end)
        {
            var bookings = _repo.GetBookings().Where(b => b.RoomId == roomId);
            return !bookings.Any(b => start < b.End && end > b.Start);
        }

        public Booking? CreateBooking(Guid roomId, DateTime start, DateTime end, List<Guid> services)
        {
            var room = _repo.GetRooms().FirstOrDefault(r => r.Id == roomId);
            if (room == null) return null;
            if (!IsAvailable(roomId, start, end)) return null;

            var total = _pricing.CalculatePrice(room, start, end, services);
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                RoomId = roomId,
                Start = start,
                End = end,
                ServiceIds = services,
                TotalPrice = total
            };

            _repo.AddBooking(booking);
            return booking;
        }
    }
}

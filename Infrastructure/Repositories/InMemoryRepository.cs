using Application.Abstract;
using Domain.Models;
namespace Infrastructure.Repositories
{
    public class InMemoryRepository : IConferenceRepository
    {
        private readonly List<Room> _rooms = new();
        private readonly List<RoomService> _services = new();
        private readonly List<Booking> _bookings = new();

        public IEnumerable<Room> GetRooms() => _rooms;
        public IEnumerable<RoomService> GetServices() => _services;
        public IEnumerable<Booking> GetBookings() => _bookings;

        public void AddRoom(Room room) => _rooms.Add(room);
        public void UpdateRoom(Room room)
        {
            var idx = _rooms.FindIndex(r => r.Id == room.Id);
            if (idx >= 0) _rooms[idx] = room;
        }
        public void RemoveRoom(Guid id) => _rooms.RemoveAll(r => r.Id == id);

        public void AddService(RoomService s) => _services.Add(s);
        public RoomService? GetService(Guid id) => _services.FirstOrDefault(s => s.Id == id);

        public void AddBooking(Booking b) => _bookings.Add(b);
    }
}

using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstract
{
    public interface IConferenceRepository
    {
        IEnumerable<Room> GetRooms();
        IEnumerable<RoomService> GetServices();
        IEnumerable<Booking> GetBookings();

        void AddRoom(Room room);
        void UpdateRoom(Room room);
        void RemoveRoom(Guid id);

        void AddService(RoomService service);
        RoomService? GetService(Guid id);

        void AddBooking(Booking booking);
    }
}

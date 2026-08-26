using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class BookingDtos
    {
        public record CreateBookingRequest(Guid RoomId, DateTime Start, DateTime End, List<Guid> ServiceIds);
    }
}

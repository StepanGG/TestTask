using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class RoomDtos
    {
        public record CreateRoomRequest(string Name, decimal HourlyRate, int Capacity, List<RoomService> Services);
        public record UpdateRoomRequest(string Name, decimal HourlyRate, int Capacity, List<RoomService> Services);

    }
}

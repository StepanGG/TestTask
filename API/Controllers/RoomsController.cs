using Domain.Models;
using static Application.DTOs.RoomDtos;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Application.Abstract;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IConferenceRepository _repo;

        public RoomsController(IConferenceRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public IActionResult Create(CreateRoomRequest req)
        {
            try
            {
                var room = new Room
                {
                    Id = Guid.NewGuid(),
                    Name = req.Name,
                    HourlyRate = req.HourlyRate,
                    Capacity = req.Capacity,
                    Services = req.Services
                };
                _repo.AddRoom(room);
                return CreatedAtAction(nameof(Get), new { id = room.Id }, room);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to create room.", details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, UpdateRoomRequest req)
        {
            try
            {
                var room = _repo.GetRooms().FirstOrDefault(r => r.Id == id);
                if (room == null) return NotFound();

                room.Name = req.Name;
                room.HourlyRate = req.HourlyRate;
                room.Capacity = req.Capacity;
                room.Services = req.Services;

                _repo.UpdateRoom(room);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to update room.", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _repo.RemoveRoom(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to delete room.", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            try
            {
                var room = _repo.GetRooms().FirstOrDefault(r => r.Id == id);
                if (room == null) return NotFound();
                return Ok(room);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to load room.", details = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult List()
        {
            try
            {
                return Ok(_repo.GetRooms());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to list rooms.", details = ex.Message });
            }
        }

        [HttpGet("search")]
        public IActionResult Search(DateTime start, DateTime end, int capacity)
        {
            try
            {
                var rooms = _repo.GetRooms().Where(r => r.Capacity >= capacity);
                var available = rooms.Where(r => !_repo.GetBookings().Any(b => b.RoomId == r.Id && start < b.End && end > b.Start));
                return Ok(available);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to search rooms.", details = ex.Message });
            }
        }
    }

}

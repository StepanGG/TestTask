using Microsoft.AspNetCore.Mvc;
using Application.Abstract;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IConferenceRepository _repo;

        public ReportsController(IConferenceRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Get total revenue for bookings within a specified date range.
        /// </summary>
        /// <param name="from">Date from which to start calculating revenue</param>
        /// <param name="to">Date until which to calculate revenue</param>
        /// <returns></returns>
        [HttpGet("revenue")]
        public IActionResult Revenue(DateTime? from = null, DateTime? to = null)
        {
            try
            {
                var bookings = _repo.GetBookings().AsQueryable();
                if (from.HasValue) bookings = bookings.Where(b => b.Start >= from.Value);
                if (to.HasValue) bookings = bookings.Where(b => b.End <= to.Value);
                var total = bookings.Sum(b => b.TotalPrice);
                return Ok(new { total });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to calculate revenue.", details = ex.Message });
            }
        }

        /// <summary>
        /// Get room utilization (total booked hours) for each room within a specified date range.
        /// </summary>
        /// <param name="from">Date from which to start calculating utilization</param>
        /// <param name="to">Date until which to calculate utilization</param>
        /// <returns></returns>
        [HttpGet("utilization")]
        public IActionResult Utilization(DateTime from, DateTime to)
        {
            try
            {
                var rooms = _repo.GetRooms();
                var result = rooms.Select(r => new
                {
                    Room = r.Name,
                    BookedHours = _repo.GetBookings().Where(b => b.RoomId == r.Id && b.Start < to && b.End > from)
                        .Sum(b => (b.End - b.Start).TotalHours)
                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to calculate utilization.", details = ex.Message });
            }
        }
    }

}

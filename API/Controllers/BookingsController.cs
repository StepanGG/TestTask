using Application.Services;
using static Application.DTOs.BookingDtos;
using Microsoft.AspNetCore.Mvc;
using Application.Abstract;

namespace API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IConferenceRepository _repo;
        private readonly BookingService _bookingService;

        public BookingsController(IConferenceRepository repo, BookingService bookingService)
        {
            _repo = repo;
            _bookingService = bookingService;
        }

        [HttpPost]
        public IActionResult Create(CreateBookingRequest req)
        {
            try
            {
                var booking = _bookingService.CreateBooking(req.RoomId, req.Start, req.End, req.ServiceIds);
                if (booking == null) return BadRequest(new { error = "Room not available or invalid" });
                return CreatedAtAction(nameof(Get), new { id = booking.Id }, booking);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to create booking.", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            try
            {
                var b = _repo.GetBookings().FirstOrDefault(x => x.Id == id);
                if (b == null) return NotFound();
                return Ok(b);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to load booking.", details = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult List()
        {
            try
            {
                return Ok(_repo.GetBookings());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to list bookings.", details = ex.Message });
            }
        }
    }

}

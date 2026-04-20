using ConsoleApp5.Dtos;
using ConsoleApp5.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleApp5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    // GET /api/reservations
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = DataStore.Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }

    // GET /api/reservations/{id}
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        return reservation is null ? NotFound() : Ok(reservation);
    }

    // POST /api/reservations
    [HttpPost]
    public IActionResult Create([FromBody] CreateReservationDto dto)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == dto.RoomId);
        if (room is null)
            return NotFound(new { message = $"Room with id {dto.RoomId} does not exist." });

        if (!room.IsActive)
            return Conflict(new { message = "Cannot create a reservation for an inactive room." });

        var candidate = MapToReservation(dto, id: 0);

        if (HasOverlap(candidate))
            return Conflict(new { message = "The reservation overlaps with an existing one for the same room on the same day." });

        candidate.Id = DataStore.NextReservationId();
        DataStore.Reservations.Add(candidate);
        return CreatedAtAction(nameof(GetById), new { id = candidate.Id }, candidate);
    }

    // PUT /api/reservations/{id}
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] UpdateReservationDto dto)
    {
        var existing = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null) return NotFound();

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == dto.RoomId);
        if (room is null)
            return NotFound(new { message = $"Room with id {dto.RoomId} does not exist." });

        if (!room.IsActive)
            return Conflict(new { message = "Cannot assign reservation to an inactive room." });

        var candidate = MapToReservation(dto, id);

        if (HasOverlap(candidate, excludeId: id))
            return Conflict(new { message = "The reservation overlaps with an existing one for the same room on the same day." });

        existing.RoomId        = dto.RoomId;
        existing.OrganizerName = dto.OrganizerName;
        existing.Topic         = dto.Topic;
        existing.Date          = dto.Date;
        existing.StartTime     = dto.StartTime;
        existing.EndTime       = dto.EndTime;
        existing.Status        = dto.Status;

        return Ok(existing);
    }

    // DELETE /api/reservations/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound();

        DataStore.Reservations.Remove(reservation);
        return NoContent();
    }

    private static Reservation MapToReservation(CreateReservationDto dto, int id) =>
        new()
        {
            Id            = id,
            RoomId        = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic         = dto.Topic,
            Date          = dto.Date,
            StartTime     = dto.StartTime,
            EndTime       = dto.EndTime,
            Status        = dto.Status,
        };

    private static Reservation MapToReservation(UpdateReservationDto dto, int id) =>
        new()
        {
            Id            = id,
            RoomId        = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic         = dto.Topic,
            Date          = dto.Date,
            StartTime     = dto.StartTime,
            EndTime       = dto.EndTime,
            Status        = dto.Status,
        };

    private static bool HasOverlap(Reservation candidate, int excludeId = -1) =>
        DataStore.Reservations.Any(r =>
            r.Id != excludeId &&
            r.RoomId == candidate.RoomId &&
            r.Date == candidate.Date &&
            r.StartTime < candidate.EndTime &&
            candidate.StartTime < r.EndTime);
}

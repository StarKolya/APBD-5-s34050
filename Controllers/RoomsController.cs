using ConsoleApp5.Dtos;
using ConsoleApp5.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleApp5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    // GET /api/rooms
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = DataStore.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly == true)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms.ToList());
    }

    // GET /api/rooms/{id}
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        return room is null ? NotFound() : Ok(room);
    }

    // GET /api/rooms/building/{buildingCode}
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding(string buildingCode)
    {
        var rooms = DataStore.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    // POST /api/rooms
    [HttpPost]
    public IActionResult Create([FromBody] CreateRoomDto dto)
    {
        var room = new Room
        {
            Id            = DataStore.NextRoomId(),
            Name          = dto.Name,
            BuildingCode  = dto.BuildingCode,
            Floor         = dto.Floor,
            Capacity      = dto.Capacity,
            HasProjector  = dto.HasProjector,
            IsActive      = dto.IsActive,
        };

        DataStore.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    // PUT /api/rooms/{id}
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] UpdateRoomDto dto)
    {
        var existing = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing is null) return NotFound();

        existing.Name         = dto.Name;
        existing.BuildingCode = dto.BuildingCode;
        existing.Floor        = dto.Floor;
        existing.Capacity     = dto.Capacity;
        existing.HasProjector = dto.HasProjector;
        existing.IsActive     = dto.IsActive;

        return Ok(existing);
    }

    // DELETE /api/rooms/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound();

        bool hasReservations = DataStore.Reservations.Any(r => r.RoomId == id);
        if (hasReservations)
            return Conflict(new { message = "Cannot delete room because it has existing reservations." });

        DataStore.Rooms.Remove(room);
        return NoContent();
    }
}

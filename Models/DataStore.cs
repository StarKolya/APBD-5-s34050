namespace ConsoleApp5.Models;

public static class DataStore
{
    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true,  IsActive = true  },
        new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true,  IsActive = true  },
        new Room { Id = 3, Name = "Room 305", BuildingCode = "B", Floor = 3, Capacity = 15, HasProjector = false, IsActive = true  },
        new Room { Id = 4, Name = "Hall A",   BuildingCode = "A", Floor = 0, Capacity = 80, HasProjector = true,  IsActive = true  },
        new Room { Id = 5, Name = "Storage",  BuildingCode = "C", Floor = 1, Capacity = 5,  HasProjector = false, IsActive = false },
    ];

    public static List<Reservation> Reservations { get; } =
    [
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak",      Topic = "C# Basics",            Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(8,  0), EndTime = new TimeOnly(10, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Kowalska",  Topic = "HTTP and REST",         Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12,30), Status = "confirmed" },
        new Reservation { Id = 3, RoomId = 1, OrganizerName = "Piotr Wiśniewski",Topic = "Git Workshop",         Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(9,  0), EndTime = new TimeOnly(11, 0), Status = "planned"   },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Maria Wójcik",   Topic = "SQL Introduction",      Date = new DateOnly(2026, 5, 15), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(15, 0), Status = "planned"   },
        new Reservation { Id = 5, RoomId = 4, OrganizerName = "Tomasz Krawczyk",Topic = "Architecture Review",   Date = new DateOnly(2026, 5, 20), StartTime = new TimeOnly(11, 0), EndTime = new TimeOnly(14, 0), Status = "cancelled" },
        new Reservation { Id = 6, RoomId = 2, OrganizerName = "Ewa Zielińska",  Topic = "Docker Fundamentals",   Date = new DateOnly(2026, 6, 1),  StartTime = new TimeOnly(9,  0), EndTime = new TimeOnly(11, 0), Status = "planned"   },
    ];

    public static int NextRoomId() => Rooms.Count == 0 ? 1 : Rooms.Max(r => r.Id) + 1;
    public static int NextReservationId() => Reservations.Count == 0 ? 1 : Reservations.Max(r => r.Id) + 1;
}


using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;

namespace HotelSystem.Tests;

// "Fakes" = låtsasversioner av repositories (test doubles, lektion 22).
// De sparar allt i listor i minnet istället för i databasen.
// Då kan vi testa reglerna i servicen utan att röra den riktiga databasen.
// Det går tack vare att servicen bara känner till interfacen.

public class FakeRoomRepository : IRoomRepository
{
    public List<Room> Rooms = new List<Room>();

    // Det här är vad "SQL-frågan" ska svara när servicen frågar efter lediga rum.
    // I testet bestämmer vi själva vilka rum som är lediga.
    public List<Room> AvailableRooms = new List<Room>();

    public List<Room> GetAll()
    {
        return Rooms;
    }

    public Room? GetById(int id)
    {
        foreach (Room room in Rooms)
        {
            if (room.Id == id) return room;
        }

        return null;
    }

    public Room? GetByNumber(int roomNumber)
    {
        foreach (Room room in Rooms)
        {
            if (room.RoomNumber == roomNumber) return room;
        }

        return null;
    }

    public List<Room> GetAvailable(DateTime from, DateTime to)
    {
        return AvailableRooms;
    }

    public void Add(Room room)
    {
        room.Id = Rooms.Count + 1;
        Rooms.Add(room);
    }

    public void Update(Room room)
    {
        // Objektet finns redan i listan.
    }

    public void Delete(int id)
    {
        Room? room = GetById(id);

        if (room != null)
        {
            Rooms.Remove(room);
        }
    }
}

public class FakeBookingRepository : IBookingRepository
{
    public List<Booking> Bookings = new List<Booking>();

    public void Add(Booking booking)
    {
        booking.Id = Bookings.Count + 1;

        int roomId = 1;

        foreach (RoomToBooking room in booking.Rooms)
        {
            room.Id = roomId;
            room.BookingId = booking.Id;
            roomId++;
        }

        Bookings.Add(booking);
    }

    // Objektet ligger redan i listan.
    public void Update(Booking booking) { }

    public void UpdateCheckedIn(int roomToBookingId, DateTime time) { }

    public void UpdateCheckedOut(int roomToBookingId, DateTime time) { }

    public List<Booking> GetAll()
    {
        return Bookings;
    }

    public Booking? GetByCode(string bookingCode)
    {
        foreach (Booking booking in Bookings)
        {
            if (booking.BookingCode == bookingCode) return booking;
        }

        return null;
    }
}

public class FakeGuestRepository : IGuestRepository
{
    public List<Guest> Guests = new List<Guest>();

    public List<Guest> GetAll()
    {
        return Guests;
    }

    public Guest? GetById(int id)
    {
        foreach (Guest guest in Guests)
        {
            if (guest.Id == id) return guest;
        }

        return null;
    }

    public void Add(Guest guest)
    {
        guest.Id = Guests.Count + 1;
        Guests.Add(guest);
    }
}

public class FakeStaffRepository : IStaffRepository
{
    public List<Staff> StaffList = new List<Staff>();

    public List<Staff> GetAll()
    {
        return StaffList;
    }

    public Staff? GetById(int id)
    {
        foreach (Staff staff in StaffList)
        {
            if (staff.Id == id) return staff;
        }

        return null;
    }
}

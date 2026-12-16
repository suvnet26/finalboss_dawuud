using HotelSystem.Models;
using HotelSystem.Services;

namespace HotelSystem.UI;
//Menuvalen för bokingar. Den frågar användaren och anropar BooingService.
public class BookingMenu
{
    private readonly BookingService _bookingService;
    private readonly RoomService _roomService;

    public BookingMenu(BookingService bookingService, RoomService roomService)
    {
        _bookingService = bookingService;
        _roomService = roomService;
    }
    //skapar en boknoing, staff är den som är inloggad
    public void CreateBooking(Staff staff)
    {
        DateTime checkIn = ConsoleInput.ReadDate("Incheckning (yyyy-MM-dd): ");
        DateTime checkOut = ConsoleInput.ReadDate("Utcheckning (yyyy-MM-dd): ");

        //visa rum som är lediga under persioden
        List<Room> availableRooms = _bookingService.GetAvailableRooms(checkIn, checkOut);
        if (availableRooms.Count == 0)
        {
            Console.WriteLine("Inga lediga rum under den perioden.");
            return;
        }
        Console.WriteLine("Lediga rum:");
        RoomMenu.PrintRooms(availableRooms);

        int guestId = ChooseGuest();

        // Rumsnumren skrivs som t.ex. 101,102
        string input = ConsoleInput.ReadString("Rumsnummer att boka (separera med komma): ");
        List<int> roomNumbers = new List<int>();
        foreach (string part in input.Split(','))
        {
            if (!int.TryParse(part.Trim(), out int number))
            {
                throw new HotelException("'" + part.Trim() + "' är inget rumsnummer.");
            }
            roomNumbers.Add(number);
        }

        Booking booking = _bookingService.CreateBooking(guestId, staff.Id, roomNumbers, checkIn, checkOut);

        Console.WriteLine("Bokningen är skapad!");
        Console.WriteLine("Bokningskod: " + booking.BookingCode);
        Console.WriteLine("Totalpris: " + booking.TotalPrice + " kr");
    }

    // Visar alla bokningar med sina rum
    public void ShowBookings()
    {
        List<Booking> bookings = _bookingService.GetAllBookings();
        if (bookings.Count == 0)
        {
            Console.WriteLine("Det finns inga bokningar.");
            return;
        }

        foreach (Booking booking in bookings)
        {
            string status = "Ej betald";
            if (booking.Cancelled)
            {
                status = "AVBOKAD";
            }
            else if (booking.Paid)
            {
                status = "Betald";
            }

            Console.WriteLine("Bokning " + booking.BookingCode + " | Gäst: " + booking.GuestName +
                              " | Totalt: " + booking.TotalPrice + " kr | " + status);

            foreach (RoomToBooking room in booking.Rooms)
            {
                string state = "Bokad";
                if (room.IsCheckedOut)
                {
                    state = "Utcheckad";
                }
                else if (room.IsCheckedIn)
                {
                    state = "Incheckad";
                }

                Console.WriteLine("    Rum " + room.RoomNumber + ": " +
                room.PlannedCheckInDate.ToString("yyyy-MM-dd") + " -> " +
                room.PlannedCheckOutDate.ToString("yyyy-MM-dd") + " (" + state + ")");
            }
            Console.WriteLine();
        }
    }

    // Visar om varje rum är ledigt, upptaget eller avstängt ett visst datum
    public void ShowRoomOverview()
    {
        DateTime date = ConsoleInput.ReadDateOrToday("Datum (yyyy-MM-dd, tomt = idag): ");

        List<Room> allRooms = _roomService.GetAllRooms();
        // Rum som är lediga natten som börjar detta datum räknas som lediga
        List<Room> availableRooms = _bookingService.GetAvailableRooms(date, date.AddDays(1));

        Console.WriteLine("Rumsöversikt " + date.ToString("yyyy-MM-dd"));
        foreach (Room room in allRooms)
        {
            string text = "UPPTAGET";
            if (!room.IsActive)
            {
                text = "AVSTÄNGT";
            }
            else
            {
                foreach (Room availableRoom in availableRooms)
                {
                    if (availableRoom.Id == room.Id)
                    {
                        text = "LEDIGT";
                    }
                }
            }
            Console.WriteLine("Rum " + room.RoomNumber + " (" + room.RoomTypeName + "): " + text);
        }
    }

    public void CheckIn()
    {
        string code = ConsoleInput.ReadString("Bokningskod: ");
        _bookingService.CheckIn(code);
        Console.WriteLine("Gästen är incheckad.");
    }

    public void CheckOut()
    {
        string code = ConsoleInput.ReadString("Bokningskod: ");
        _bookingService.CheckOut(code);
        Console.WriteLine("Gästen är utcheckad. Tack för besöket!");
    }

    public void Pay()
    {
        string code = ConsoleInput.ReadString("Bokningskod: ");
        _bookingService.MarkAsPaid(code);
        Console.WriteLine("Bokningen är markerad som betald.");
    }

    public void Cancel()
    {
        string code = ConsoleInput.ReadString("Bokningskod: ");
        _bookingService.CancelBooking(code);
        Console.WriteLine("Bokningen är avbokad.");
    }

    // Välj en befintlig gäst eller skapa en ny
    private int ChooseGuest()
    {
        Console.WriteLine("Gäster:");
        foreach (Guest guest in _bookingService.GetGuests())
        {
            Console.WriteLine("  " + guest.Id + ": " + guest.Name);
        }

        int id = ConsoleInput.ReadInt("Ange gäst-ID, eller 0 för ny gäst: ");
        if (id != 0)
        {
            return id;
        }

        string name = ConsoleInput.ReadString("Gästens namn: ");
        Guest newGuest = _bookingService.AddGuest(name);
        return newGuest.Id;
    }
}

        
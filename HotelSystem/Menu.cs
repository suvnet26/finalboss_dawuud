
using MySqlConnector;

public class Menu
{
    private readonly RoomRepository _roomRepository;
    private readonly GuestRepository _guestRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ReviewRepository _reviewRepository;
    private readonly BookingService _bookingService;

    public Menu(RoomRepository roomRepository, GuestRepository guestRepository, IBookingRepository bookingRepository,
    ReviewRepository reviewRepository, BookingService bookingService)
    {
        _roomRepository = roomRepository;
        _guestRepository = guestRepository;
        _bookingRepository = bookingRepository;
        _reviewRepository = reviewRepository;
        _bookingService = bookingService;
    }
    //Huvudloppen: visa menyn, läs val, kör rätt
    public void Start()
    {
        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = ReadText("Välj: ");

            try
            {
                switch (choice)
                {
                    case "1": ShowRooms(); break;
                    case "2": AddRoom(); break;
                    case "3": UpdateRoom(); break;
                    case "4": DeleteRoom(); break;
                    case "5": AddGuest(); break;
                    case "6": ShowGuest(); break;
                    case "7": MakeBooking(); break;
                    case "8": ShowBooking(); break;
                    case "9": CheckInGuest(); break;
                    case "10": CheckOutGuest(); break;
                    case "11": CancelBookingFromMenu(); break;
                    case "12": AddReview(); break;
                    case "13": ShowReviews(); break;
                    case "0": running = false; break;
                    default : Console.WriteLine("Ogiltigt val."); break;
                }
            }
            catch(MySqlException ex)
            {
                //Fångar databasfel så att programmet inte kraschar
                Console.WriteLine("Databasfel: " + ex.Message);
            }
            Console.WriteLine();
        }
    }
    private void ShowMenu()
    {
        Console.WriteLine("====HOTELSYSTEM====");
        Console.WriteLine("1. Visa alla rum");
        Console.WriteLine("2. Lägg till rum");
        Console.WriteLine("3. Ändra rum");
        Console.WriteLine("4. Ta bort rum");
        Console.WriteLine("5. Lägg till gäst");
        Console.WriteLine("6. Visa gäster");
        Console.WriteLine("7. Skapa bokning");
        Console.WriteLine("8. Visa bokningar");
        Console.WriteLine("9. Checka in");
        Console.WriteLine("10. Checka ut");
        Console.WriteLine("11. Avboka");
        Console.WriteLine("12. Lägg till recension");
        Console.WriteLine("13. Visa recensioner");
        Console.WriteLine("0. Avsluta");
    }
    //Visa alla rum
    private void ShowRooms()
    {
        foreach(Room room in _roomRepository.GetAllRooms())
        {
            Console.WriteLine($"{room.RoomId} | Rum {room.RoomNumber} | {room.RoomTypeName} | {room.PricePerNight} Kr | {room.Status}");
        }
    }
    //lägger till ett nytt rum
    private void AddRoom()
    {
        string roomNumber = ReadText("Rumsnummer");
        int roomTypeId = ReadInt("RoomTypeId");
        decimal price = ReadDecimal("Pris per natt: ");

        _roomRepository.AddRoom(roomNumber, roomTypeId, price);
        Console.WriteLine("Rum tillagt.");
    }
    // Uppdatera ett befintligt rum
    private void UpdateRoom()
    {
        int roomId = ReadInt("RoomId: ");
        int roomTypeId = ReadInt("Ny RoomTypeId: ");
        decimal price = ReadDecimal("Nytt pris per natt: ");
        string status = ReadText("Status  (Available/Maintenance):");

        bool ok = _roomRepository.UpdateRoom(roomId, roomTypeId, price, status);
        Console.WriteLine(ok ? "Rum uppdaterat." : "Rummet hittades inte.");
    }
    //Tar bort ett rum
    private void DeleteRoom()
    {
        int roomId = ReadInt("RoomId: ");
        try
        {
            bool ok = _roomRepository.DeleteRoom(roomId);
            Console.WriteLine(ok ? "Rum borttaget." : "Rummet hittades inte.");
        }
        catch (MySqlException)
        {
            Console.WriteLine("Rummet används i en bokning och kan inte tas bort");
        }
    }
    // Lägger till en ny gäst
    private void AddGuest()
    {
        string name = ReadText("Name: ");
        string phone = ReadText("Telefon: ");

        Guest guest = new Guest();
        guest.Name = name;
        guest.Phone = phone;
        _guestRepository.Add(guest);

        Console.WriteLine($"Gäst tillagd med id {guest.GuestId}.");
    }
    //Visa alla gäster
    private void ShowGuest()
    {
        foreach (Guest guest in _guestRepository.GetAll())
        {
            Console.WriteLine($"{guest.GuestId} | {guest.Name} | {guest.Phone}");
        }
    }
    //Bokningar
    private void MakeBooking()
    {
        int guestId = ReadInt("Gäst-ID: ");
        DateTime checkIn = ReadDate("Incheckning (yyyy-MM-dd):");
        DateTime checkOut = ReadDate("Utcheckning (yyyy-MM-dd): ");

        List<Room> availableRooms = _roomRepository.GetAvailableRooms(checkIn, checkOut);

        Console.WriteLine($"Lediga rum:");
        foreach(Room room in availableRooms)
        {
            Console.WriteLine($"{room.RoomId} | {room.RoomNumber} | {room.RoomTypeName} | {room.PricePerNight} kr" );
        }
        // Användaren väljer rum ett i taget. Tom rad avslutar valet.
        List<Room> selectedRooms = new List<Room>();
        while (true)
        {
            string input = ReadText("Ange RoomId att lägga till (tom rad = klar):");
            if(input == "")
            {
                break;
            }
            int roomId;
            if(!int.TryParse(input, out roomId))
            {
                Console.WriteLine("Skriv ett heltal.");
                continue;
            }
            Room? chosen = null;
            foreach(Room room in availableRooms)
            {
                if(room.RoomId == roomId)
                {
                    chosen = room;
                }
            }
            if(chosen == null)
            {
                Console.WriteLine("Rummet finns inte bland de lediga.");
            }
            else if (selectedRooms.Contains(chosen))
            {
                Console.WriteLine("Rummet är redan valt. ");
            }
            else
            {
                selectedRooms.Add(chosen);
                Console.WriteLine("Rum tillagt i bokningen");
            }
        }
        bool ok = _bookingService.CreateBooking(guestId, selectedRooms, checkIn, checkOut);
        Console.WriteLine(ok ? "Bokningen skapad." : "Bokningen kunde inte skapas.Kontrollera datum och rum.");
    }
    private void ShowBooking()
    {
        foreach(Booking booking in _bookingRepository.GetAllBookings())
        {
            Console.WriteLine($"{booking.BookingId} | {booking.GuestName} | {booking.CheckInDate:yyyy-MM-dd} - {booking.CheckOutDate:yyyy-MM-dd} | {booking.Status} | {booking.TotalPrice} kr");
        }
    }
    private void CheckInGuest()
    {
        int bookingId = ReadInt("Bokning-ID: ");
        bool ok = _bookingService.CheckIn(bookingId);
        Console.WriteLine(ok ? "Gästen är incheckad." : "Bokningen hittades inte.");
    }
    private void CheckOutGuest()
    {
        int bookingId = ReadInt("Bokning-ID: ");
        bool ok = _bookingService.CheckOut(bookingId);
        Console.WriteLine(ok ? "Gästen är utcheckad." : "Bokningen hittades inte.");
    }
    private void CancelBookingFromMenu()
    {
        int bookingId = ReadInt("Bokning-ID: ");
        bool ok = _bookingService.CancelBooking(bookingId);
        Console.WriteLine(ok ? "Bokningen är avbokad." : "Bokningen hittades inte.");
    }
    //Recensioner
    private void AddReview()
    {
        int bookingId = ReadInt("Bokning-ID: ");
        int rating = ReadInt("Betyg (1-5): ");
        while(rating < 1 || rating > 5)
        {
            Console.WriteLine("Betyget måste vara mellan 1 och 5. ");
            rating = ReadInt("Betyg (1-5): ");
        }
        string comment = ReadText("Kommentar: ");
        _reviewRepository.AddReview(bookingId, rating, comment);
        Console.WriteLine("Recensionen är sparad.");
    }
    private void ShowReviews()
    {
        foreach(Review review in _reviewRepository.GetAllReviews())
        {
            Console.WriteLine($"{review.ReviewId} | {review.GuestName} | {review.Rating}/5 | {review.Comment}");
        }
    }
    //Hjälpmetoder för inmatning
    private string ReadText(string text)
    {
        Console.WriteLine(text);
        return Console.ReadLine() ?? "";
    }
    private int ReadInt(string text)
    {
        int value;
        while(!int.TryParse(ReadText(text), out value))
        {
            Console.WriteLine("Skriv ett heltal.");
        }
        return value;
    }
    private decimal ReadDecimal(string text)
    {
        decimal value;
        while(!decimal.TryParse(ReadText(text), out value))
        {
            Console.WriteLine("Skriv ett tal.");
        }
        return value;
    }
    private DateTime ReadDate(string text)
    {
        DateTime value;
        while(!DateTime.TryParse(ReadText(text), out value))
        {
            Console.WriteLine("Skriv ett datum.. till exempel 2025-12-12.");
        }
        return value;
    }
}
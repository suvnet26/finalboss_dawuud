using HotelSystem.Models;
using HotelSystem.Services;
namespace HotelSystem.UI;

//Huvudmenyn: visar valen och skickar vidare ill rätt metod.
public class MainMenu
{
    private readonly BookingService _bookingService;
    private readonly ReviewService _reviewService;
    private readonly RoomMenu _roomMenu;
    private readonly BookingMenu _bookingMenu;

    public MainMenu(RoomService roomService, BookingService bookingService, ReviewService reviewService)
    {
        _bookingService = bookingService;
        _roomMenu = new RoomMenu(roomService);
        _reviewService = reviewService;
        _bookingMenu = new BookingMenu(bookingService, roomService);
    }
    public void Run()
    {
        //vem sitter vid datorn? det sparas på varje bokning.
        Staff staff = ChooseStaff();

        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== HOTELSYSTEMET (inloggad: " + staff.Name + ") ===");
            Console.WriteLine("1. Visa alla rum");
            Console.WriteLine("2. Lägg till rum");
            Console.WriteLine("3. Rumsöversikt (lediga/upptagna)");
            Console.WriteLine("4. Skapa bokning");
            Console.WriteLine("5. Visa alla bokningar");
            Console.WriteLine("6. Check in");
            Console.WriteLine("7. Check ut");
            Console.WriteLine("8. Registera betalning");
            Console.WriteLine("9. Avboka bokning");
            Console.WriteLine("10. Updatera rum (pris och tillgänglighet)");
            Console.WriteLine("11. Ta bort rum");
            Console.WriteLine("12. Hanterarecentioner");
            Console.WriteLine("0. Avsluta");

            int choice = ConsoleInput.ReadInt("Val: ");
            Console.WriteLine();

            //try/catch: fångar fel så att programmet inte kraschar
            try
            {
                switch (choice)
                {
                    case 1: _roomMenu.ShowRooms(); break;
                    case 2: _roomMenu.AddRoom(); break;
                    case 3: _bookingMenu.ShowRoomOverview(); break;
                    case 4: _bookingMenu.CreateBooking(staff); break;
                    case 5: _bookingMenu.ShowBookings(); break;
                    case 6: _bookingMenu.CheckIn(); break;
                    case 7: _bookingMenu.CheckOut(); break;
                    case 8: _bookingMenu.Pay(); break;
                    case 9: _bookingMenu.Cancel(); break;
                    case 10: _roomMenu.UpdateRoom(); break;
                    case 11: _roomMenu.DeleteRoom(); break;
                    case 12:
                    Console.WriteLine("Recensionsfunktionen kopplas in här."); break;
                    case 0: running = false; break;
                    default: Console.WriteLine("Ogiltigt val."); break;
                }
            }
            catch(HotelException ex)
            {
                //en regel bröts. Visa meddelande för personalen .
                Console.WriteLine("Fel: " + ex.Message);
            }
            catch (Exception ex)
            {
                //Något ovöntat gick fel, t.ex. databasen, visa inget tekniskt.
                Console.WriteLine("Ett oväntat fel inträffade. Försök igen.");
                Console.WriteLine(ex.Message);
            }
        }
        Console.WriteLine("Hej då!");
    }
    //Frågar vem som är inloggad tills man väljer ett ID som finns
    private Staff ChooseStaff()
    {
        List<Staff> staffList = _bookingService.GetStaff();
        while (true)
        {
            Console.WriteLine("Välj personal: ");
            foreach(Staff staff in staffList)
            {
                Console.WriteLine(" " + staff.Id + ": " + staff.Name);

            }
            int id = ConsoleInput.ReadInt("Ange ID: ");
            foreach(Staff staff in staffList)
            {
                if(staff.Id == id)
                {
                    return staff;
                }
            }
            Console.WriteLine("Det ID:t finns inte, försök igen.");
        }
    }
}
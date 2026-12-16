using HotelSystem.Models;
using HotelSystem.Services;
namespace HotelSystem.UI;

//Menyvalen för rum, den frågar användaren och anropar RoomService.
//Inga regler här, bara in- och utmatning
public class RoomMenu
{
    private readonly RoomService _roomService;
    public RoomMenu(RoomService roomService)
    {
        _roomService = roomService;
    }
    public void ShowRooms()
    {
        PrintRooms(_roomService.GetAllRooms());
    }
    public void AddRoom()
    {
        //visa rumstyperna så att man vet vilket ID man ska välja.
        Console.WriteLine("Rumstyper:");
        foreach(RoomType type in _roomService.GetRoomTypes())
        {
            Console.WriteLine(" " + type.Id + ": " + type.Name + " (plats för " + type.Capacity + ")");
        }

        int number = ConsoleInput.ReadInt("Rumsnummer: ");
        decimal price = ConsoleInput.ReadDecimal("Pris per natt: ");
        int typeId = ConsoleInput.ReadInt("Rumstyp-ID: ");

        Room room = _roomService.AddRoom(number, price, typeId);
        Console.WriteLine("Rum " + room.RoomNumber + " lades till.");
    }
    //Static så att BookingMenu också kan skriva ut en lista med rum
    public static void PrintRooms(List<Room> rooms)
    {
        if(rooms.Count == 0)
        {
            Console.WriteLine("Inga rum att visa.");
            return;
        }
        foreach(Room room in rooms)
        {
            string status = room.IsActive ? "I drifr" : "Avstängt";
            Console.WriteLine("Rum " + room.RoomNumber + " | " + room.RoomTypeName + " | " + 
            room.RoomPrice + " kr/natt | " + status);
        }
    }
    // Ändra pris och om rummet är i drift
    public void UpdateRoom()
    {
        ShowRooms();
        int number = ConsoleInput.ReadInt("Vilket rumsnummer vill du ändra? ");
        decimal price = ConsoleInput.ReadDecimal("Nytt pris per natt: ");
        int active = ConsoleInput.ReadInt("I drift? (1 = ja, 0 = avstängt):");

        _roomService.UpdateRoom(number, price, active == 1);
        Console.WriteLine("Rummet uppdaterades.");
    }

    //Ta bort ett rum
    public void DeleteRoom()
    {
        ShowRooms();
        int number = ConsoleInput.ReadInt("Rumsnummer att ta bort: ");

        _roomService.DeleteRoom(number);
        Console.WriteLine("Rummet togs bort.");
    }
}
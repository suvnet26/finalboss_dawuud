using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;

namespace HotelSystem.Services;

// SERVICE = reglerna ("får man göra detta?").
// Den känner varken till SQL eller Console. Den pratar med repositories via interfaces.
public class RoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IRoomTypeRepository _roomTypeRepository;

    // Repositories skickas in utifrån (se Program.cs)
    public RoomService(IRoomRepository roomRepository, IRoomTypeRepository roomTypeRepository)
    {
        _roomRepository = roomRepository;
        _roomTypeRepository = roomTypeRepository;
    }

    public List<Room> GetAllRooms()
    {
        return _roomRepository.GetAll();
    }

    public List<RoomType> GetRoomTypes()
    {
        return _roomTypeRepository.GetAll();
    }

    // Lägger till ett nytt rum, efter att reglerna kontrollerats
    public Room AddRoom(int roomNumber, decimal price, int roomTypeId)
    {
        // Regel 1: rumstypen måste finnas
        if (_roomTypeRepository.GetById(roomTypeId) == null)
        {
            throw new HotelException("Rumstypen finns inte.");
        }

        // Regel 2: rumsnumret får inte redan vara taget
        if (_roomRepository.GetByNumber(roomNumber) != null)
        {
            throw new HotelException("Rum " + roomNumber + " finns redan.");
        }

        // Regel 3 och 4 (nummer och pris större än 0) kontrolleras av Room-klassen själv
        Room room = new Room
        {
            RoomNumber = roomNumber,
            RoomPrice = price,
            RoomTypeId = roomTypeId
        };

        _roomRepository.Add(room);
        return room;
    }

    // Ändrar pris och om rummet är i drift (tillgänglighet)
    public void UpdateRoom(int roomNumber, decimal newPrice, bool isActive)
    {
        Room? room = _roomRepository.GetByNumber(roomNumber);
        if (room == null)
        {
            throw new HotelException("Rum " + roomNumber + " finns inte.");
        }

        room.RoomPrice = newPrice; // Room kontrollerar att priset är större än 0
        room.IsActive = isActive;
        _roomRepository.Update(room);
    }

    // Tar bort ett rum
    public void DeleteRoom(int roomNumber)
    {
        Room? room = _roomRepository.GetByNumber(roomNumber);
        if (room == null)
        {
            throw new HotelException("Rum " + roomNumber + " finns inte.");
        }

        try
        {
            _roomRepository.Delete(room.Id);
        }
        catch (Exception)
        {
            // Databasen vägrar ta bort ett rum som har bokningar
            throw new HotelException("Rummet kunde inte tas bort. Det har troligen bokningar. Stäng av det istället.");
        }
    }
}
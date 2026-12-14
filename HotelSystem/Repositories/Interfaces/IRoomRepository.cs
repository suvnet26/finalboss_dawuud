using HotelSystem.Models;

namespace HotelSystem.Repositories.Interfaces;

public interface IRoomRepository
{
    List<Room> GetAll();
    Room? GetById(int id);
    Room? GetByNumber(int roomNumber);
    List<Room> GetAvailable(DateTime from ,DateTime to);
    void Add(Room room);
    void Update(Room room);
    void Delete(int id);
}
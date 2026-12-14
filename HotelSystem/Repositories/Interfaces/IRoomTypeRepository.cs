using HotelSystem.Models;
namespace HotelSystem.Repositories.Interfaces;

public interface IRoomTypeRepository
{
    List<RoomType> GetAll();
    RoomType? GetById(int id);
}
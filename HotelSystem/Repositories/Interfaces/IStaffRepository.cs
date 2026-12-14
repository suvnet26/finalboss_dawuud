using HotelSystem.Models;
namespace HotelSystem.Repositories.Interfaces;

public interface IStaffRepository
{
   List<Staff> GetAll();
   Staff? GetById(int Id); 
}


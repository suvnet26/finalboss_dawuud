
using HotelSystem.Models;

namespace HotelSystem.Repositories.Interfaces;

public interface IBookingRepository
{
    List<Booking> GetAll();

    Booking? GetByCode(string bokningCode);

    void Add(Booking booking);

    void Update(Booking booking);

    void UpdateCheckedIn(int roomToBookingId, DateTime date);

    void UpdateCheckedOut(int roomToBookingId, DateTime date);
}

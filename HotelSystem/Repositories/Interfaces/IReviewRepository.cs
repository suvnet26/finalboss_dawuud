using HotelSystem.Models;

namespace HotelSystem.Repositories.Interfaces;

public interface IReviewRepository
{
    List<Review> GetAll();
    Review? GetByBookingId(int bookingId);
    void Add(Review review);
}
using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;

namespace HotelSystem.Services;

public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IBookingRepository _bookingRepository;

    public ReviewService(
        IReviewRepository reviewRepository,
        IBookingRepository bookingRepository)
    {
        _reviewRepository = reviewRepository;
        _bookingRepository = bookingRepository;
    }

    public List<Review> GetAllReviews()
    {
        return _reviewRepository.GetAll();
    }

    public void AddReview(Review review, string bookingCode)
    {
        if (review.Grade < 1 || review.Grade > 5)
            throw new HotelException("Betyget måste vara mellan 1 och 5.");

        if (string.IsNullOrWhiteSpace(review.Comments))
            throw new HotelException("Recensionen får inte vara tom.");

          Booking? booking = _bookingRepository.GetByCode(bookingCode);

        if (_reviewRepository.GetByBookingId(review.BookingId) != null)
            throw new HotelException("Bokningen har redan en recension.");

        _reviewRepository.Add(review);
    }
}
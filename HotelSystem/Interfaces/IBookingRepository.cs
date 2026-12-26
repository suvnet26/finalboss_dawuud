
public interface IBookingRepository
{
    int AddBooking(int guestId, DateTime checkIn, DateTime checkOut, decimal totalPrice);
    void AddRoomToBooking(int BookingId, int roomId, decimal pricePerNight);
    bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut);
    bool ChangeStatus(int BookingId, string newStatus);
    List<Booking> GetAllBookings();
}

public class BookingService
{
    private readonly IBookingRepository _bookingRepository;

    public BookingService(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    //Antal nätter gånger pris per natt
    public static decimal CalculateTotalPrice(DateTime checkIn, DateTime checkOut, decimal pricePerNight)
    {
        int nights = (checkOut - checkIn).Days;
        return nights * pricePerNight;
    }
    //Kontrollera att datumen är giltiga
    public static bool CheckDates(DateTime checkIn, DateTime checkOut, DateTime today)
    {
        return checkIn.Date >= today.Date && checkOut > checkIn;
    }
    //Skapa ny bokning
    public bool CreateBooking(int guestId, List<Room> rooms, DateTime checkIn, DateTime checkOut)
    {
        //kontrollera att minst ett rum har valts
        if(rooms.Count == 0)
        {
            return false;
        }
        //KOntrollera att datumen är giltiga
        if(!CheckDates(checkIn, checkOut, DateTime.Today))
        {
            return false;
        }
        //kontrollera alla rum innan något sparas
        foreach (Room room in rooms)
        {
            if (!_bookingRepository.IsRoomAvailable(room.RoomId, checkIn, checkOut))
            {
                return false;
            }           
        }
            //Räkna ut priset för alla rum
            decimal total = 0;
            foreach (Room room in rooms)
            {
                total += CalculateTotalPrice(checkIn, checkOut, room.PricePerNight);
            }
            //Spara bokningen och lägger till rummen
            int bookingId = _bookingRepository.AddBooking(guestId, checkIn, checkOut, total);
            foreach (Room room in rooms)
            {
                _bookingRepository.AddRoomToBooking(bookingId, room.RoomId, room.PricePerNight);
            }
            return true; 
    }
    //Checkar in gästen
    public bool CheckIn(int bookingId)
    {
        return _bookingRepository.ChangeStatus(bookingId, "CheckedIn");
    }
    //Checkar ut gästen
    public bool CheckOut(int bookingId)
    {
        return _bookingRepository.ChangeStatus(bookingId, "CheckedOut");
    }
    //Avbokar bokningen
    public bool CancelBooking(int bookingId)
    {
        return _bookingRepository.ChangeStatus(bookingId, "Cancelled");
    }
}

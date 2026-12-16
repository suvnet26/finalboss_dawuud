using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;
namespace HotelSystem.Services;
//reglerna för bokningar såsom skapa, betala, avboka, checka in och ut.
public class BookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;
    private IGuestRepository _guestRepository;
    private IStaffRepository _staffRepository;

    public BookingService(IBookingRepository bookingRepository, IRoomRepository roomRepository,
    IGuestRepository guestRepository, IStaffRepository staffRepository)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _guestRepository = guestRepository;
        _staffRepository = staffRepository;
    }
    //Gäster och personal
    public List<Guest> GetGuests()
    {
        return _guestRepository.GetAll();
    }
    public List<Staff> GetStaff()
    {
        return _staffRepository.GetAll();
    }
    public Guest AddGuest(string name)
    {
        Guest guest = new Guest{Name = name};
        _guestRepository.Add(guest);
        return guest;
    }
    // Lediga rum
    public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
    {
        CheckDates(checkIn, checkOut);
        return _roomRepository.GetAvailable(checkIn.Date, checkOut.Date);
    }
    //skapa boking
    public Booking CreateBooking(int guestId, int staffId, List<int>roomNumbers, DateTime checkIn, DateTime checkOut)
    {
        CheckDates(checkIn, checkOut);
        if(roomNumbers.Count == 0)
        {
            throw new HotelException("Du måste välja minst ett rum.");

        }
        if(_guestRepository.GetById(guestId) == null)
        {
            throw new HotelException("Gästen finns inte.");
        }
        if(_staffRepository.GetById(staffId) == null)
        {
            throw new HotelException("Personalen finns inte.");
        }
        // hämtar rum som är lediga mellan incheckningsdatum och utcheckningsdatum
        List<Room> availableRooms = _roomRepository.GetAvailable(checkIn.Date, checkOut.Date);
        
        //ränka ut hur många nätter gästen ska bo.
        int nights = (checkOut.Date - checkIn.Date).Days;
        decimal totalPrice = 0;

        // skapa en ny boking med bokingskod, gäst och personal
        Booking booking = new Booking
        {
            BookingCode = CreateBookingCode(),
            GuestId = guestId,
            StaffId = staffId
        };
        foreach(int roomNumber in roomNumbers)
        {
            Room? room = _roomRepository.GetByNumber(roomNumber);
            if(room == null)
            {
                throw new HotelException("Rum " + roomNumber + " finns inte.");
            }
            if (!room.IsActive)
            {
                throw new HotelException("Rum " + roomNumber + " är avstängt.");
            }
            //är rummet bland de lediga
            bool isAvailable = false;
            foreach(Room availableRoom in availableRooms)
            {
                if(availableRoom.Id == room.Id)
                {
                    isAvailable = true;
                }
            }
            if (!isAvailable)
            {
                throw new HotelException("Rum " + roomNumber + " är inte ledigt under perioden");
            }
            //pris per natt * antal nätter
            totalPrice += room.RoomPrice * nights;

            RoomToBooking roomToBooking = new RoomToBooking
            {
                PlannedCheckInDate = checkIn.Date,
                PlannedCheckOutDate = checkOut.Date,
                RoomId = room.Id,
                RoomNumber = room.RoomNumber    
            };
            booking.Rooms.Add(roomToBooking);
        }
        booking.TotalPrice = totalPrice;
        _bookingRepository.Add(booking);
        return booking;
    }
    //Betala och avboka
    public void MarkAsPaid(string BookingCode)
    {
        Booking booking = FindBooking(BookingCode);
        if (booking.Cancelled)
        {
            throw new HotelException("Bokningen är avbokad.");
        }
        if (booking.Paid)
        {
            throw new HotelException("Bokingen är redan betald.");
        }
        booking.Paid = true;
        _bookingRepository.Update(booking);
    }
    public void CancelBooking(string bookingCode)
    {
        Booking booking = FindBooking(bookingCode);

        if (booking.Cancelled)
        {
            throw new HotelException("Bokningen är redan avbokad.");
        }
        //Har någon checkat in kan man inte avboka
        foreach(RoomToBooking room in booking.Rooms)
        {
            if(room.ActualCheckInDate != null)
            {
                throw new HotelException("Gästen har redan checkat in.");
            }
        }    
        booking.Cancelled= true;
        _bookingRepository.Update(booking);    
    }
        // in och utcheckning
        public void CheckIn(string bookingCode)
    {
        Booking booking = FindBooking(bookingCode);
        if (booking.Cancelled)
        {
            throw new HotelException("Bokingen är avbokad.");
        }
        //Först kontrollera alla rum
        foreach(RoomToBooking room in booking.Rooms)
        {
            if(room.ActualCheckInDate != null)
            {
                throw new HotelException("Rum " + room.RoomNumber + " är redan incheckat");
            }
            if(DateTime.Today < room.PlannedCheckInDate.Date)
            {
                throw new HotelException("Rum " + room.RoomNumber + " kan inte checkas in före " + 
                room.PlannedCheckInDate.ToString("yyyy-MM-dd") + ".");
            }
        }
        //sedan sparar incheckningen
        DateTime now = DateTime.Now;
        foreach(RoomToBooking room in booking.Rooms)
        {
            room.ActualCheckInDate= now;
            _bookingRepository.UpdateCheckedIn(room.Id, now);
        }
    }
    public void CheckOut(string bookingCode)
    {
        Booking booking = FindBooking(bookingCode);
        if (booking.Cancelled)
        {
            throw new HotelException("Bokningen är avbokad.");
        }
        //Man kan inte checkat ut utan att ha checkat in
        foreach(RoomToBooking room in booking.Rooms)
        {
            if(room.ActualCheckInDate == null)
            {
                throw new HotelException("Rum " + room.RoomNumber + " är inte incheckat");
            }
            if(room.ActualCheckOutDate != null)
            {
                throw new HotelException("Rum " + room.RoomNumber + " är redan utcheckat.");
            }
        }
        DateTime now = DateTime.Now;
        foreach(RoomToBooking room in booking.Rooms)
        {
            room.ActualCheckOutDate = now;
            _bookingRepository.UpdateCheckedOut(room.Id, now);
        }

    }
    // VISA BOKNINGAR
    public List<Booking> GetAllBookings()
    {
        return _bookingRepository.GetAll();
    }
    public Booking? GetByCode(string bookingCode)
    {
        return _bookingRepository.GetByCode(bookingCode.Trim().ToUpper());
    }

    //Privata hjälpmetoder
    //datum måste vara rimligt
    private void CheckDates(DateTime checkIn, DateTime checkOut)
    {
        if(checkOut.Date <= checkIn.Date)
        {
            throw new HotelException("Utcheckning måste vara efter inchecknig.");
        }
        if(checkIn.Date < DateTime.Today)
        {
            throw new HotelException("Du kan inte boka bakåt i tiden.");
        }
    }
    //Hämtar en bokning med hjälp av bokningskoden
    //om bokningen inte hittas visas ett felmeddelande.
    private Booking FindBooking(string bookingCode)
    {
        Booking? booking = _bookingRepository.GetByCode(bookingCode.Trim().ToUpper());
        if(booking == null)
        {
            throw new HotelException("Ingen bokning med den koden.");
        }
        return booking;
    }
    //Skapa en unik bokingskod med slumpmässiga tecken t.ex. BK-1A234CD
    private static string CreateBookingCode()
    {
        return "BK-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
    }
}
using HotelSystem.Models;
using HotelSystem.Services;
using Xunit;

namespace HotelSystem.Tests;

// Tester av reglerna i BookingService. Vi använder låtsas-repositories (se TestFakes.cs),
// så inget sparas i den riktiga databasen.
// Överlappskontrollen ligger i SQL:en (RoomRepository.GetAvailable) och testas i DataGrip.
// Här testar vi att servicen följer svaret från den.
public class BookingTests
{
    private readonly FakeRoomRepository _rooms = new FakeRoomRepository();
    private readonly FakeBookingRepository _bookings = new FakeBookingRepository();
    private readonly FakeGuestRepository _guests = new FakeGuestRepository();
    private readonly FakeStaffRepository _staff = new FakeStaffRepository();
    private readonly BookingService _service;

    // Konstruktorn körs före varje test och förbereder (Arrange)
    public BookingTests()
    {
        // Rum 101 är i drift och ledigt, rum 102 är avstängt
        Room room101 = new Room { Id = 1, RoomNumber = 101, RoomPrice = 1000, IsActive = true };
        Room room102 = new Room { Id = 2, RoomNumber = 102, RoomPrice = 1000, IsActive = false };
        _rooms.Rooms.Add(room101);
        _rooms.Rooms.Add(room102);
        _rooms.AvailableRooms.Add(room101); // SQL-frågan skulle bara hitta rum 101

        _guests.Guests.Add(new Guest { Id = 1, Name = "Kalle Anka" });
        _staff.StaffList.Add(new Staff { Id = 1, Name = "Anna" });

        _service = new BookingService(_bookings, _rooms, _guests, _staff);
    }

    // Hjälpmetod: boka rum 101 från "idag + startDays" till "idag + endDays"
    private Booking BookRoom101(int startDays, int endDays)
    {
        return _service.CreateBooking(1, 1, new List<int> { 101 },
            DateTime.Today.AddDays(startDays), DateTime.Today.AddDays(endDays));
    }

    [Fact]
    public void CreateBooking_TwoNights_CalculatesTotalPrice()
    {
        Booking booking = BookRoom101(10, 12);

        Assert.Equal(2000m, booking.TotalPrice); // 2 nätter x 1000 kr
    }

    [Fact]
    public void CreateBooking_RoomNotAvailable_Throws()
    {
        _rooms.AvailableRooms.Clear(); // nu är inget rum ledigt

        Assert.Throws<HotelException>(() => BookRoom101(10, 12));
    }

    [Fact]
    public void CreateBooking_InactiveRoom_Throws()
    {
        Assert.Throws<HotelException>(() =>
            _service.CreateBooking(1, 1, new List<int> { 102 },
                DateTime.Today.AddDays(10), DateTime.Today.AddDays(12)));
    }

    [Fact]
    public void CreateBooking_CheckOutBeforeCheckIn_Throws()
    {
        Assert.Throws<HotelException>(() => BookRoom101(5, 3));
    }

    [Fact]
    public void CreateBooking_InThePast_Throws()
    {
        Assert.Throws<HotelException>(() => BookRoom101(-3, -1));
    }

    [Fact]
    public void CheckIn_BeforePlannedDate_Throws()
    {
        Booking booking = BookRoom101(5, 7); // börjar om fem dagar

        Assert.Throws<HotelException>(() => _service.CheckIn(booking.BookingCode));
    }

    [Fact]
    public void CheckIn_Today_SetsCheckInDate()
    {
        Booking booking = BookRoom101(0, 2); // börjar idag

        _service.CheckIn(booking.BookingCode);

        Booking? saved = _service.GetByCode(booking.BookingCode);
        Assert.NotNull(saved);
        Assert.NotNull(saved.Rooms[0].ActualCheckInDate);
    }

    [Fact]
    public void CheckOut_WithoutCheckIn_Throws()
    {
        Booking booking = BookRoom101(0, 2);

        Assert.Throws<HotelException>(() => _service.CheckOut(booking.BookingCode));
    }

    [Fact]
    public void CheckInThenCheckOut_Works()
    {
        Booking booking = BookRoom101(0, 2);

        _service.CheckIn(booking.BookingCode);
        _service.CheckOut(booking.BookingCode);

        Booking? saved = _service.GetByCode(booking.BookingCode);
        Assert.NotNull(saved);
        Assert.True(saved.Rooms[0].IsCheckedOut);
    }

    [Fact]
    public void CancelBooking_AfterCheckIn_Throws()
    {
        Booking booking = BookRoom101(0, 2);
        _service.CheckIn(booking.BookingCode);

        Assert.Throws<HotelException>(() => _service.CancelBooking(booking.BookingCode));
    }
}
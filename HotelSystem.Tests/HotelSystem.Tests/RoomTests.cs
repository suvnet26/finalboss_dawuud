
using System;
using HotelSystem.Models;
using Xunit;

namespace HotelSystem.Tests;

// Enhetstester av reglerna i modellerna. Inga databaser behövs.
// Varje test har tre delar: Arrange (förbered), Act (gör), Assert (kontrollera).

public class RoomTests
{
    [Fact]
    public void Room_NegativePrice_Throws()
    {
        Room room = new Room(); // Arrange

        Assert.Throws<HotelException>(() => room.RoomPrice = -5);
    }

    [Fact]
    public void Room_ZeroRoomNumber_Throws()
    {
        Room room = new Room();

        Assert.Throws<HotelException>(() => room.RoomNumber = 0);
    }

    [Fact]
    public void Room_IsActiveByDefault()
    {
        Room room = new Room();

        Assert.True(room.IsActive);
    }

    [Fact]
    public void Guest_EmptyName_Throws()
    {
        Guest guest = new Guest();

        Assert.Throws<HotelException>(() => guest.Name = "   ");
    }

    [Fact]
    public void RoomToBooking_StateFollowsActualDates()
    {
        RoomToBooking roomToBooking = new RoomToBooking();

        Assert.False(roomToBooking.IsCheckedIn); // Ingen har checkat in

        roomToBooking.ActualCheckInDate = DateTime.Now;

        Assert.True(roomToBooking.IsCheckedIn);  // Incheckad
        Assert.False(roomToBooking.IsCheckedOut);

        roomToBooking.ActualCheckOutDate = DateTime.Now;

        Assert.True(roomToBooking.IsCheckedOut); // Utcheckad
        Assert.False(roomToBooking.IsCheckedIn);
    }
}

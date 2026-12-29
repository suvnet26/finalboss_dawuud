using Xunit;

public class BookingServiceTests
{
    [Fact]
    public void CalculateTotalPrice_ThreeNights_ReturnsThreeTimmesPrice()
    {
        DateTime checkIn = new DateTime(2025, 1, 10);
        DateTime checkOut = new DateTime(2025, 1, 13);

        decimal result = BookingService.CalculateTotalPrice(checkIn, checkOut, 800m);

        Assert.Equal(2400m, result);
    }
    [Fact]
    public void CheckDates_CheckOutBeforeCheckIn_ReturnsFalse()
    {
        DateTime today = new DateTime(2025, 1, 1);
        DateTime checkIn = new DateTime(2025, 1, 5);
        DateTime checkOut = new DateTime(2025, 1, 3);    
        
        bool result = BookingService.CheckDates(checkIn, checkOut, today);
        Assert.False(result);
    }
    [Fact]
    public void CheckDates_ValidDates_ReturnsTrue()
    {
        DateTime today = new DateTime(2025, 1, 1);
        DateTime checkIn = new DateTime(2025, 1, 5);
        DateTime checkOut = new DateTime(2025, 1, 8);
    
        bool result = BookingService.CheckDates(checkIn, checkOut, today);
    
        Assert.True(result);
    }
}
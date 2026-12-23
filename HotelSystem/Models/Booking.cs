public class Booking
{
    public int BookingId{get; set;}
    public string GuestName{get; set;} = "";
    public DateTime CheckInDate{get; set;}
    public DateTime CheckOutDate{get; set;}
    public string Status{get; set;} = "";
    public decimal TotalPrice{get; set;}
}
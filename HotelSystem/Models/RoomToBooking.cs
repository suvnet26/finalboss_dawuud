namespace HotelSystem.Models;

//kopplingen mellan en bokning och ett rum med datum
//en bokning kan ha flera rum och ett rum kan finnas i många bokningar, dvs olika datum
public class RoomToBooking
{
    public int Id{get; set;}
    public DateTime PlannedCheckInDate{get; set;}
    public DateTime PlannedCheckOutDate{get; set;}

    public DateTime? ActualCheckInDate{get; set;}
    public DateTime? ActualCheckOutDate{get; set;}

    //visar rummets nummer, som hämtas från Rooms-tabellen.
    public int RoomId{get; set;}
    public int BookingId{get; set;}
    public int RoomNumber{get; set;}

    //kontrollera om gästen har checkat in men inte checkat ut.
    public bool IsCheckedIn
    {
        get
        {
            return ActualCheckInDate != null && ActualCheckOutDate==null;

        }
    
    }
    //kontrollera om gästen har checkat ut från rummet.
    public bool IsCheckedOut
    {
        get
        {
            return ActualCheckOutDate != null;
        }
    }

}
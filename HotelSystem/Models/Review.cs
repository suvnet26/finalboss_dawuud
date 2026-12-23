public class Review
{
    public int ReviewId{get; set;}
    public int BookingId{get; set;}
    public string GuestName{get; set;} = "";
    public int Rating {get; set;}
    public string Comment{get; set;} = "";
    public DateTime CreatedAt{get; set;}
}
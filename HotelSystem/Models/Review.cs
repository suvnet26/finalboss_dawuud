namespace HotelSystem.Models;

public class Review
{
    public int Id{get;set;}
    public string Comments{get; set;}= "";
    public int Grade{get; set;}
    public int BookingId{get;set;}
    public string BookingCode { get; set; } = "";
}
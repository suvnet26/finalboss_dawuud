using System.Linq;
namespace HotelSystem.Models;

public class Booking
{
    public int Id{get; set;}
    public string BookingCode{get;set;}
    public int GuestId{get; set;}
    public decimal TotalPrice{get;set;}
    public bool Paid{get; set;}
    public bool Cancelled{get; set;}
    public int StaffId{get; set;}
    //För att personal ska se gästens namn
    public string GuestName{get; set;}

    //Listan över rum som ingår i gästens bokning
    public List<RoomToBooking> Rooms {get; set;} = new List<RoomToBooking>();

//Kontrollera om gästen har checkat ut från bokningen
public bool IsCheckedOut => Rooms.Count> 0 && Rooms.All(r=> r.IsCheckedOut);
}
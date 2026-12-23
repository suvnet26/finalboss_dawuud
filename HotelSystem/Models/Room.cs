using System.Dynamic;

public class Room
{
    public int RoomId{get; set;}
    public string RoomNumber{get; set;} = "";
    public string RoomTypeName{get; set;} = "";
    public decimal PricePerNight{get; set;}
    public string Status{get; set;} = "";
}
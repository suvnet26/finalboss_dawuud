namespace HotelSystem.Models;

public class Room
{
    private int _roomNumber;
    private decimal _roomPrice;
    public int Id{get; set;}

    public int RoomNumber
    {
        get{return _roomNumber;}
    set{if( value<=0)
    throw new HotelException("Rumsnummmer måste vara större än 0");
    _roomNumber= value; }    
    }
    public decimal RoomPrice
    {
        get{return _roomPrice;}
        set{ if(value<=0)
        throw new HotelException("Priset måste vara större än 0");
        _roomPrice= value;}
    }
    public int RoomTypeId{get; set;}
    public bool IsActive{get; set;}= true;
    public string RoomTypeName{get; set;}= "";
}

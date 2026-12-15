namespace HotelSystem.Models;

public class Room
{
    private int _roomNumber;
    private decimal _roomPrice;
    public int Id{get; set;}
    // rumsnumret måste vara större än 0
    public int RoomNumber
    {
        get{return _roomNumber;}
        set
        {
            if( value <= 0)
            {
                 throw new HotelException("Rumsnummmer måste vara större än 0");  
            }
         _roomNumber = value;
    }
}
    //priset måste vara större än 0.
    public decimal RoomPrice
    {
        get{return _roomPrice;}
        set
        {
            if(value <= 0)
            {
                throw new HotelException("Priset måste vara större än 0");

            }
            _roomPrice= value;
        }
    }
    public int RoomTypeId{get; set;}
    //true= rummet är aktiv och kan bokas, false = rummet är avständt.
    public bool IsActive{get; set;}= true;
    //innehåller namnet på rumstypen, som hämtas från RoomType-tabellen
    public string RoomTypeName{get; set;}= "";
}

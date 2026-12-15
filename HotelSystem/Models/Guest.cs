namespace HotelSystem.Models;

public class Guest
{
    private string _name = "";
    public int Id{get; set;}

    public string Name
    {
        get{return _name;}
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            throw new HotelException("Gästen namn får inte vara tomt");
            _name =value.Trim();
        }
    }
}
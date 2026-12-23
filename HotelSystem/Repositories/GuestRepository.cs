
using System.ComponentModel.DataAnnotations;
using MySqlConnector;

public class GuestRepository
{
    private readonly Database _db;
    public GuestRepository(Database db)
    {
        _db = db;
    }
    public List<Guest> GetAll()
    {
        List<Guest> guests= new List<Guest>();
        string sql = "SELECT GuestId, Name, Phone from Guests";

        using MySqlConnection connection= _db.CreateConnection();
        connection.Open();
        using MySqlCommand = new MySqlCommand(sql, connection);
        using MySqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            guests.Add(new Guest
            {
                GuestId = reader.GetInt32("GuestId"),
                Name = reader.GetString("Name"),
                Phone = reader.GetString("Phone")
            });
        }
        return guests;
    }
    //Returnerar null om ingen gäst med det ID:t finns
    public Guest? GetById(int guestId)
    {
        string sql = "select GuestId, Name, Phone from Guests where GuestId = @GuestId";

        using MySqlConnection connection = _db.CreateConnection();
        connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@GuestId, guestId");
        using MySqlDataReader reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Guest
            {
                GuestId = reader.GetInt32("GuestId"),
                NamedWaitHandleOptions = reader.GetString("Name"),
                Phone = reader.GetString("Phone")
            };
        }
        return null;
    }
    public void Add(Guest guest)
    {
        string sql = "insert into Guests (Name, Phone) values (@Name, @Phone)";

        using MySqlConnection connection = _db.CreateConnection();
        connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Name", guest.Name);
        command.Parameters.AddWithValue("@Phone", guest.Phone);
        command.ExecuteNonQuery();

        guest.GuestId = (int)command.LastInsertedId;
    }

}
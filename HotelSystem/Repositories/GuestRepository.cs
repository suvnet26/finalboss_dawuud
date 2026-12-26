

using MySqlConnector;

public class GuestRepository
{
    private readonly Database db;
    public GuestRepository(Database database)
    {
        db = database;
    }
    //Hämtar alla gäster
    public List<Guest> GetAll()
    {
        List<Guest> guests= new List<Guest>();
        string sql = "SELECT GuestId, Name, Phone from Guests";

        using (var connection= db.CreateConnection())
        {
            connection.Open();
            var command= new MySqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Guest guest = new Guest();
            guest.GuestId = reader.GetInt32("GuestId");
            guest.Name = reader.GetString("Name");
            guest.Phone = reader.GetString("Phone");
            guests.Add(guest);            
        }
    }
        return guests;
    }
    //Hämtar en gäst med ID, eller null om gästen inte finns
    public Guest? GetById(int guestId)
    {
        string sql = "select GuestId, Name, Phone from Guests where GuestId = @GuestId";

        using(var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@GuestId", guestId);
            using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            Guest guest = new Guest();
            guest.GuestId = reader.GetInt32("GuestId");
            guest.Name = reader.GetString("Name");
            guest.Phone = reader.GetString("Phone");
            return guest;
        }
    }
     return null;
    }
    //Lägger till en gäst och sätter GUESTID på objektet.
    public void Add(Guest guest)
    {
        string sql = "insert into Guests (Name, Phone) values (@Name, @Phone)";

        using (var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", guest.Name);
            command.Parameters.AddWithValue("@Phone", guest.Phone);
            command.ExecuteNonQuery();

            guest.GuestId = (int)command.LastInsertedId;
        }
       
    }

}
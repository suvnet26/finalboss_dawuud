using MySqlConnector;
public class RoomRepository
{
    private readonly Database _db;
    public RoomRepository(Database db)
    {
        _db = db;
    }
    public void AddRoom(string roomNumber, int roomTypeId, decimal pricePerNight)
    {
        string sql = "insert into Rooms(RoomNumber, RoomTypeId, PricePerNight, Status) values(@RoomNumber, @RoomTypeId, @Price, 'Available')";

        using MySqlConnection connection = _db.CreateConnection();
        connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@RoomNumber", roomNumber);
        command.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
        command.Parameters.AddWithValue("@Price", pricePerNight);
        command.ExecuteNonQuery();

    }
    // Uppdaterar rumstyp, pris och status. Returnerar false om rummet inte finns.
    public bool UpdateRoom(int roomId, int roomTypeId, decimal pricePerNight, string status)
    {
        string sql = "UPDATE Rooms SET RoomTypeId = @RoomTypeId, PricePerNight = @Price, Status = @Status WHERE RoomId = @RoomId";

        using MySqlConnection connection = _db.CreateConnection();
        connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@RoomId", roomId);
        command.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
        command.Parameters.AddWithValue("@Price", pricePerNight);
        command.Parameters.AddWithValue("@Status", status);

        return command.ExecuteNonQuery() > 0;
    }

    // Returnerar false om rummet inte finns. Kastar MySqlException om rummet finns i en bokning.
    public bool DeleteRoom(int roomId)
    {
        string sql = "DELETE FROM Rooms WHERE RoomId = @RoomId";

        using MySqlConnection connection = _db.CreateConnection();
        connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@RoomId", roomId);

        return command.ExecuteNonQuery() > 0;
    }

    public List<Room> GetAllRooms()
    {
        string sql = @"SELECT r.RoomId, r.RoomNumber, rt.Name AS RoomTypeName, r.PricePerNight, r.Status
                       FROM Rooms r
                       JOIN RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId
                       ORDER BY r.RoomNumber";

        List<Room> rooms = new List<Room>();
        using MySqlConnection connection = _db.CreateConnection();
        connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        using MySqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            rooms.Add(new Room
                
            {
                RoomId = reader.GetInt32("RoomId"),
                RoomNumber = reader.GetString("RoomNumber"),
                RoomTypeName = reader.GetString("RoomTypeName"),
                PricePerNight = reader.GetDecimal("PricePerNight"),
                Status = reader.GetString("Status")
            });
        }
        return rooms;
            
        }
         // Visar lediga rum: status Available och ingen överlappande bokning 

       public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
    {
        string sql = @"SELECT r.RoomId, r.RoomNumber, rt.Name AS RoomTypeName, r.PricePerNight, r.Status
        FROM Rooms r
        JOIN RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId
        WHERE r.Status = 'Available'
        AND r.RoomId NOT IN ( SELECT br.RoomId
        FROM BookingRooms br
        JOIN Bookings b ON br.BookingId = b.BookingId
        WHERE b.Status IN ('Booked', 'CheckedIn')
        AND b.CheckInDate < @CheckOut
        AND b.CheckOutDate > @CheckIn)
        ORDER BY r.RoomNumber";

        List<Room> rooms = new List<Room>();

        using MySqlConnection connection = _db.CreateConnection();
        connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@CheckIn", checkIn);
        command.Parameters.AddWithValue("@CheckOut", checkOut);
        using MySqlDataReader reader = command.ExecuteReader();

        while(reader.Read())
        {
                rooms.Add(new Room
            {
                RoomId = reader.GetInt32("RoomId"),
                RoomNumber = reader.GetString("RoomNumber"),
                RoomTypeName = reader.GetString("RoomTypeName"),
                PricePerNight = reader.GetDecimal("PricePerNight"),
                Status = reader.GetString("Status")
            });
        }
        return rooms;
    }
}



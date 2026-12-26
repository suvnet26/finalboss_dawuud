using MySqlConnector;
public class RoomRepository
{
    private readonly Database db;
    public RoomRepository(Database database)
    {
        db = database;
    }
    //lägger till ett nytt rum med status Available
    public void AddRoom(string roomNumber, int roomTypeId, decimal pricePerNight)
    {
        string sql = "insert into Rooms(RoomNumber, RoomTypeId, PricePerNight, Status) values(@RoomNumber, @RoomTypeId, @Price, 'Available')";

        using (var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@RoomNumber", roomNumber);
            command.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
            command.Parameters.AddWithValue("@Price", pricePerNight);
            command.ExecuteNonQuery();
        } 
    }
    // Uppdaterar rumstyp, pris och status. Returnerar false om rummet inte finns.
    public bool UpdateRoom(int roomId, int roomTypeId, decimal pricePerNight, string status)
    {
        string sql = "UPDATE Rooms SET RoomTypeId = @RoomTypeId, PricePerNight = @Price, Status = @Status WHERE RoomId = @RoomId";

        using (var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@RoomId", roomId);
            command.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
            command.Parameters.AddWithValue("@Price", pricePerNight);
            command.Parameters.AddWithValue("@Status", status);

            return command.ExecuteNonQuery() > 0;
        }
        
    }

    // Tar bort ett rum. Returnerar false om rummet inte finns. Kastar MySqlException om rummet finns i en bokning.
    public bool DeleteRoom(int roomId)
    {
        string sql = "DELETE FROM Rooms WHERE RoomId = @RoomId";

        using (var connection = db.CreateConnection())
        {
            connection.Open();
           var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@RoomId", roomId);

            return command.ExecuteNonQuery() > 0;
        }
      
    }
    //Hämtar alla rum
    public List<Room> GetAllRooms()
    {
        string sql = @"SELECT r.RoomId, r.RoomNumber, rt.Name AS RoomTypeName, r.PricePerNight, r.Status
        FROM Rooms r
        JOIN RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId
        ORDER BY r.RoomNumber";

        List<Room> rooms = new List<Room>();

        using(var connection = db.CreateConnection())
    {
        connection.Open();
        var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Room room = new Room();
                
            
            room.RoomId = reader.GetInt32("RoomId");
            room.RoomNumber = reader.GetString("RoomNumber");
            room.RoomTypeName = reader.GetString("RoomTypeName");
            room.PricePerNight = reader.GetDecimal("PricePerNight");
            room.Status = reader.GetString("Status");
            rooms.Add(room);
        } 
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

        using (var connection = db.CreateConnection())
        {
               connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@CheckIn", checkIn);
        command.Parameters.AddWithValue("@CheckOut", checkOut);
        using MySqlDataReader reader = command.ExecuteReader();

        while(reader.Read())
        {
            Room room = new Room();
            room.RoomId = reader.GetInt32("RoomId");
            room.RoomNumber = reader.GetString("RoomNumber");
            room.RoomTypeName = reader.GetString("RoomTypeName");
            room.PricePerNight = reader.GetDecimal("PricePerNight");
            room.Status = reader.GetString("Status");
            rooms.Add(room);
        }
    }
    return rooms;        
    }
}



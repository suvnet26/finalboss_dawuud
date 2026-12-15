using MySqlConnector;
using HotelSystem.Data;
using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;

namespace HotelSystem.Repositories;
public class RoomRepository : IRoomRepository
{
    private readonly DatabaseConnection _database;
    
    private const string SELECTRooms = "SELECT r.ID, r.Room_Number, r.RoomPrice, r.RoomTypeId, r.IsActive, t.Name AS RoomTypeName " +
    "FROM Rooms r JOIN RoomType t ON t.ID = r.RoomTypeId ";

    public RoomRepository(DatabaseConnection database)
    {
        _database= database;
    }

    //Hämta alla rum
    public List<Room> GetAll()
    {
        List<Room>rooms= new List<Room>();
        using var connection= _database.GetConnection();
        connection.Open();
        string sql = SELECTRooms + "order by r.Room_Number";

        using var command= new MySqlCommand(sql, connection);
        using var reader= command.ExecuteReader();

        while (reader.Read())
        {
            Room room = new Room();
            room.Id= reader.GetInt32("ID");
            room.RoomNumber= reader.GetInt32("Room_Number");
            room.RoomPrice=reader.GetDecimal("RoomPrice");
            room.RoomTypeId= reader.GetInt32("RoomTypeId");
            room.IsActive= reader.GetBoolean("IsActive");
            room.RoomTypeName= reader.GetString("RoomTypeName");
            rooms.Add(room);
        }
        return rooms;
    }
    //Hämta ett rum med id
    public Room? GetById(int id)
    {
        using var connection= _database.GetConnection();
        connection.Open();   

        string sql= SELECTRooms + "where r.ID= @id";
        using var command= new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader= command.ExecuteReader();

        if (reader.Read())
        {
            Room room= new Room();

            room.Id= reader.GetInt32("ID");
            room.RoomNumber= reader.GetInt32("Room_Number");
            room.RoomPrice=reader.GetDecimal("RoomPrice");
            room.RoomTypeId= reader.GetInt32("RoomTypeId");
            room.IsActive= reader.GetBoolean("IsActive");
            room.RoomTypeName = reader.GetString("RoomTypeName");
            return room;
        } 
        return null;
    }
    //Hämta ett rum med rums nummer, t.ex.101 eller null
    public Room? GetByNumber(int roomNumber)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string sql = SELECTRooms + "where r.Room_Number= @number";

        using var command= new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@number", roomNumber);
        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            Room room = new Room();
            room.Id= reader.GetInt32("ID");
            room.RoomNumber= reader.GetInt32("Room_Number");
            room.RoomPrice=reader.GetDecimal("RoomPrice");
            room.RoomTypeId= reader.GetInt32("RoomTypeId");
            room.IsActive= reader.GetBoolean("IsActive");
            room.RoomTypeName = reader.GetString("RoomTypeName");

            return room;
        }
        return null;

    }
    //Lägg ett nytt rum
    public void Add(Room room)
    {
        using var connection= _database.GetConnection();
        connection.Open();

        string sql= "insert into Rooms(Room_Number, RoomPrice, RoomTypeId, IsActive) " +
        "values (@number, @price, @typeId, @active)";
        using var command= new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@number", room.RoomNumber);
        command.Parameters.AddWithValue("@price", room.RoomPrice);
        command.Parameters.AddWithValue("@typeId", room.RoomTypeId);
        command.Parameters.AddWithValue("@active", room.IsActive);

        command.ExecuteNonQuery();
        //Id som databas skapar
        room.Id= (int)command.LastInsertedId;
    }
    //uppdatera ett rum såsom nummer, pris, rumstyp osv.
    public void Update(Room room)
    {
        using var connection= _database.GetConnection();
        connection.Open();

        string sql= "Update Rooms " +
        "set Room_Number = @number, RoomPrice = @price, RoomTypeId = @typeId, IsActive= @active " +
        "where ID = @id";

         using var command= new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@number", room.RoomNumber);
        command.Parameters.AddWithValue("@price", room.RoomPrice);
        command.Parameters.AddWithValue("@typeId", room.RoomTypeId);
        command.Parameters.AddWithValue("@active", room.IsActive);
        command.Parameters.AddWithValue("@id", room.Id); //utan id uppdateras inget rum
        command.ExecuteNonQuery();
    }
    //Ta bort ett rum
    public void Delete(int id)
    {
        using var connection= _database.GetConnection();
        connection.Open();

        string sql= @"DELETE FROM Rooms where ID = @id";

        using var command= new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
    }
    //Hämta lediga rum
    public List<Room> GetAvailable(DateTime from, DateTime to)
    {
        List<Room> rooms= new List<Room>();
        using var connection= _database.GetConnection();
        connection.Open();

        string sql= SELECTRooms + 
        "where r.IsActive = 1 " +
        "and not exists( " + " SELECT 1 " + "from RoomToBooking rb " + 
        "join Bookings b on b.Id = rb.BookingId " +
        "where  rb.RoomId = r.ID " +
        "and b.Cancelled = 0 " +
        "and rb.ActualCheckOutDate IS NULL" +
        "and rb.PlannedCheckInDate < @to " +
        "and rb.PlannedCheckOutDate > @from " +
        ") " + "order by r.Room_Number";

        using var command= new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@from", from);
        command.Parameters.AddWithValue("@to", to);
        using var reader= command.ExecuteReader();

        while (reader.Read())
        {
            Room room = new Room();
            room.Id= reader.GetInt32("ID");
            room.RoomNumber= reader.GetInt32("Room_Number");
            room.RoomPrice=reader.GetDecimal("RoomPrice");
            room.RoomTypeId= reader.GetInt32("RoomTypeId");
            room.IsActive= reader.GetBoolean("IsActive");
            room.RoomTypeName = reader.GetString("RoomTypeName");
            rooms.Add(room);

        }
        return rooms;
    }

}
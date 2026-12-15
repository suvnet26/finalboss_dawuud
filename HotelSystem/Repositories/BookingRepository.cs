using MySqlConnector;
using HotelSystem.Data;
using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;


namespace HotelSystem.Repositories;
public class BookingRepository : IBookingRepository
{
    private readonly DatabaseConnection _database;
    public BookingRepository(DatabaseConnection database)
    {
        _database = database;
    }
    //spara bokningar och dess rum
    //antingen spara allt eller inget.
    //Hämta alla bokningar med gästens namn samt rum, då får vi aldrig en boking utan rum
    public void Add(Booking booking)
    {
        using var connection = _database.GetConnection();
        connection.Open();
        // använder en transaction så att bokningen och rummen sparas tillsammans
        using var transaction = connection.BeginTransaction();

        string sql = "insert into Bookings (BookingCode, GuestId, TotalPrice, Paid, Cancelled, StaffId)" + 
        "values (@code, @guestId, @total, @paid, @cancelled, @staffId)";

        using var command = new MySqlCommand(sql, connection, transaction);

        command.Parameters.AddWithValue("@code", booking.BookingCode);
        command.Parameters.AddWithValue("@guestId", booking.GuestId);
        command.Parameters.AddWithValue("@total", booking.TotalPrice);
        command.Parameters.AddWithValue("@paid", booking.Paid);
        command.Parameters.AddWithValue("@cancelled", booking.Cancelled);
        command.Parameters.AddWithValue("@staffId", booking.StaffId);
        command.ExecuteNonQuery();
        booking.Id = (int)command.LastInsertedId;

            //spara varje rum i bokingen, actual-datum
    foreach (RoomToBooking room in booking.Rooms)
    {
        string roomsql = "insert into RoomToBooking (PlannedCheckInDate, PlannedCheckOutDate, RoomId, BookingId)" +
        "values (@plannedIn, @plannedOut, @roomId, @bookingId)";
        
        using var roomCommand = new MySqlCommand(roomsql, connection, transaction);
        roomCommand.Parameters.AddWithValue("@plannedIn", room.PlannedCheckInDate);
        roomCommand.Parameters.AddWithValue("@plannedOut", room.PlannedCheckOutDate);
        roomCommand.Parameters.AddWithValue("@roomId", room.RoomId);
        roomCommand.Parameters.AddWithValue("@bookingId", booking.Id);
        roomCommand.ExecuteNonQuery();

        room.Id = (int)roomCommand.LastInsertedId;
        room.BookingId = booking.Id;
    }
        transaction.Commit(); //metoden sparar alla ändringar i databasen, bokingen och rummen
}
    // uppdatera betald och avbokad
    public void Update(Booking booking)
    {
        using var connection = _database.GetConnection();
        connection.Open();
        string sql = "update Bookings set Paid = @paid, Cancelled = @cancelled where ID = @id";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@paid", booking.Paid);
        command.Parameters.AddWithValue("@cancelled", booking.Cancelled);
        command.Parameters.AddWithValue("@id", booking.Id);
        command.ExecuteNonQuery();
    }
    //sparar när gästen checkade in
    public void UpdateCheckedIn(int roomToBookingId, DateTime time)
    {
        using var connection = _database.GetConnection();
        connection.Open();
        string sql = "update RoomToBooking set ActualCheckInDate = @time where ID = @id";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@time", time);
        command.Parameters.AddWithValue("@id", roomToBookingId);
        command.ExecuteNonQuery();
    }
    //sparar när gästen checkade ut
    public void UpdateCheckedOut(int roomToBookingId, DateTime time)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string sql = "update RoomToBooking set ActualCheckOutDate = @time where ID = @id";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@time", time);
        command.Parameters.AddWithValue("@id", roomToBookingId);
        command.ExecuteNonQuery();
    }
    //alla bokningar med gästens namn
    public List<Booking> GetAll()
    {
        List<Booking> bookings= new List<Booking>();
        using var connection= _database.GetConnection();
        connection.Open();

        string sql = "SELECT b.ID, b.BookingCode, b.GuestId, b.TotalPrice, " +
        "b.Paid, b.Cancelled, b.StaffId, " +
        "g.Name as GuestName " +
        "FROM Bookings b join Guests g on g.ID = b.GuestId " +
        "order by b.ID";

        using (var command =  new MySqlCommand(sql, connection))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
        { 
            Booking booking= new Booking
            {
                Id = reader.GetInt32("ID"),
                BookingCode= reader.GetString("BookingCode"),
                GuestId= reader.GetInt32("GuestId"),
                Paid = reader.GetBoolean("Paid"),
                Cancelled = reader.GetBoolean("Cancelled"),
                StaffId = reader.GetInt32("StaffId"),
                GuestName = reader.GetString("GuestName")
            };
            //kontrollera att priset inte är NULL innan vi hämtar det
            if(reader["TotalPrice"] != DBNull.Value)
                {
                    booking.TotalPrice = reader.GetDecimal("TotalPrice");
                }
                bookings.Add(booking);
            }
            
        }
           //Hämta rummen för varje bokning
            foreach (Booking booking in bookings)
         {
            LoadRooms(connection, booking);
         }
         return bookings;
    }
    //hämtar en bokning med hjälp av bokingskoden
    public Booking? GetByCode(string bokningCode)
    {
        List<Booking> bookings = GetAll();
        foreach(Booking booking in bookings)
        {
            if(booking.BookingCode == bokningCode)
            {
                return booking;
            }
        }
        return null;
    }
    //hämta rummen so hör till en bokning,
    public void LoadRooms(MySqlConnection connection, Booking booking)
    {
        string sql = "select rb.ID, rb.PlannedCheckInDate, rb.PlannedCheckOutDate, " +
        "rb.ActualCheckInDate, rb.ActualCheckOutDate, rb.RoomId, r.Room_Number " +
        "from RoomToBooking rb join Rooms r on r.ID = rb.RoomId " +
        "where rb.BookingId = @bookingId";

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@bookingId", booking.Id);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            RoomToBooking room = new RoomToBooking
            {
                Id= reader.GetInt32("ID"),
                PlannedCheckInDate = reader.GetDateTime("PlannedCheckInDate"),
                PlannedCheckOutDate = reader.GetDateTime("PlannedCheckOutDate"),
                RoomId = reader.GetInt32("RoomId"),
                BookingId = booking.Id,
                RoomNumber = reader.GetInt32("Room_Number")
            };

            //hämtar in och utckeckningstiden om de finns i databasen
            if(reader["ActualCheckInDate"] != DBNull.Value)
            {
                room.ActualCheckInDate = reader.GetDateTime("ActualCheckInDate");
            }
            if(reader["ActualCheckOutDate"] != DBNull.Value)
            {
                room.ActualCheckOutDate = reader.GetDateTime("ActualCheckOutDate");
            }
            booking.Rooms.Add(room);
        }

    }

    
}
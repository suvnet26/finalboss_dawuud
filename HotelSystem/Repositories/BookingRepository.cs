using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks.Dataflow;
using MySqlConnector;
public class BookingRepository : IBookingRepository
{
    private readonly Database db;
    public BookingRepository(Database database)
    {
        db = database;
    }
    // Skapar bokningen och returnera det nya BookingId
    public int AddBooking(int guestId, DateTime checkIn, DateTime checkOut, decimal totalPrice)
    {
        string sql = "insert into Bookings (GuestId, CheckIn, CheckOut, Status, TotalPrice, CreatedAt) " +
        "values (@GuestId, @CheckIn, @CheckOut, 'Booked', @TotalPrice, NOW(()";

        using (var connection = db.CreateConnection())
        {
             connection.Open();
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@GuestId", guestId);
        command.Parameters.AddWithValue("@CheckIn", checkIn);
        command.Parameters.AddWithValue("@CheckOut", checkOut);
        command.Parameters.AddWithValue("@TotalPrice", totalPrice);
        command.ExecuteNonQuery();

        return(int)command.LastInsertedId;
        }
       
    }
    
    // Kopplar ett rum till en bokning
    public void AddRoomToBooking(int bookingId, int roomId, decimal pricePerNight)
    {
        string sql = "insert into BookingRooms (BookingId, RoomId, BookedPricePerNight) values(@BookingId, @RoomId, @Price)";

        using (var connection = db.CreateConnection())
        {
            connection.Open();
            using MySqlCommand command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@BookingId", bookingId);
            command.Parameters.AddWithValue("@RoomId", roomId);
            command.Parameters.AddWithValue("@PricePerNight", pricePerNight);
            command.ExecuteNonQuery();
        }
    }
    //Returnerar true om rummet är ledigt under de valda datum
    public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
    {
        string sql = "select count(*) from BookingRooms br " + 
        "join Bookings b on br.BookingId = b.BookingId " +
        "where br.RoomId = @RoomId " +
        "and b.Status in ('Booked', 'CheckedIn') " +
        "and b.CheckInDate < @CheckOut " +
        "and b.CheckOutDate > @CheckIn";

        using (var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@RoomId", roomId);
            command.Parameters.AddWithValue("@CheckIn", checkIn);
            command.Parameters.AddWithValue("@CheckOut", checkOut);

            long count = Convert.ToInt32(command.ExecuteScalar());
            return count == 0;
        } 
    }
    //Ändra bokningens status
    public bool ChangeStatus(int bookingId, string newStatus)
    {
        string sql = "update Bookings set Status where BookingId = @BookingId";

        using(var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Status", newStatus);
            command.Parameters.AddWithValue("@BookingId", bookingId);
            return command.ExecuteNonQuery() > 0;
        }
    }
    //Hämta alla bookingar med gästens namn
    public List<Booking> GetAllBookings()
    {
        string sql = "select b.BookingId, g.Name as GuestName, b.CheckInDate, b.CheckOutDate, b.Status, b.TotalPrice " +
        "from Bookings b " +
        "join Guests g on b.GuestId = g.GuestId " +
        "order by b.CheckInDate";

        List<Booking> bookings= new List<Booking>();
        using(var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Booking booking = new Booking();
                booking.BookingId = reader.GetInt32("BookingId");
                booking.GuestName = reader.GetString("GuestName");
                booking.CheckInDate = reader.GetDateTime("CheckInDate");
                booking.CheckOutDate = reader.GetDateTime("CheckOutDate");
                booking.Status = reader.GetString("Status");
                booking.TotalPrice = reader.GetDecimal("TotalPrice");
                bookings.Add(booking); 
            }
        }
        return bookings;
    }
}
using System.Text;
using MySqlConnector;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("====HotelSystem====");

Console.Write("Användarnamn för databasen: ");
string user = Console.ReadLine() ?? "";

Console.Write("Lösenord för databasen: ");
string password = Console.ReadLine() ?? "";

string connectionString = $"Server=comet-direct.usbx.me;Port=17815;Database=yh_dawuud_hotelsystem;User ID={user};Password={password};";
Database db = new Database(connectionString);

try
{
    using var connection = db.CreateConnection();
    connection.Open();
    Console.WriteLine("Anslutningen till databasen lyckades.");
}
catch (MySqlException ex)
{
    Console.WriteLine("Kunde inte ansluta till databasen: ");
    Console.WriteLine(ex.Message);
    return;
}

GuestRepository guestRepository = new GuestRepository(db);
RoomRepository roomRepository = new RoomRepository(db);
BookingRepository bookingRepository = new BookingRepository(db);
ReviewRepository reviewRepository = new ReviewRepository(db);

BookingService bookingService = new BookingService(bookingRepository);

Menu menu = new Menu(roomRepository, guestRepository, bookingRepository, reviewRepository, bookingService);
menu.Start();
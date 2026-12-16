using MySqlConnector;
namespace HotelSystem.Data
{
    public class DatabaseConnection
    {
        private readonly string _connectionString=
        "Server=comet-direct.usbx.me;Port=17815;Database=yh_dawuud_hotelsystem;User ID=yh_dawuud;CjnYfi6v#TvMkP;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
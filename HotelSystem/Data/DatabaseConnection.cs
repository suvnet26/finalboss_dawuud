using MySqlConnector;

namespace HotelSystem.Data
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            Environment.GetEnvironmentVariable("HOTELSYSTEM_CONNECTION")
            ?? throw new Exception("Database connection is missing.");

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}

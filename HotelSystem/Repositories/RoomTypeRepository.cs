
using MySqlConnector;
using HotelSystem.Data;
using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;

namespace HotelSystem.Repositories;

public class RoomTypeRepository : IRoomTypeRepository
{
    private readonly DatabaseConnection _database;

    public RoomTypeRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Hämta alla rumstyper
    public List<RoomType> GetAll()
    {
        List<RoomType> roomTypes = new List<RoomType>();

        using var connection = _database.GetConnection();
        connection.Open();

        string sql = "SELECT ID, Name, Capacity FROM RoomType";

        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            RoomType roomType = new RoomType();
            roomType.Id = reader.GetInt32("ID");
            roomType.Name = reader.GetString("Name");
            roomType.Capacity = reader.GetInt32("Capacity");

            roomTypes.Add(roomType);
        }

        return roomTypes;
    }

    // Hämta rumstyp med ID
    public RoomType? GetById(int id)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string sql = "SELECT ID, Name, Capacity FROM RoomType WHERE ID = @id";

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            RoomType roomType = new RoomType();
            roomType.Id = reader.GetInt32("ID");
            roomType.Name = reader.GetString("Name");
            roomType.Capacity = reader.GetInt32("Capacity");

            return roomType;
        }

        return null;
    }
}

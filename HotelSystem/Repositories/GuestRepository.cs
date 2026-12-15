using MySqlConnector;
using HotelSystem.Data;
using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;
namespace HotelSystem.Repositories;

public class GuestRepository : IGuestRepository
{
    private readonly DatabaseConnection _database;
    public GuestRepository(DatabaseConnection database)
    {
        _database = database;
    }
    public List<Guest> GetAll()
    {
        List<Guest> guests= new List<Guest>();
        using var connection = _database.GetConnection();
        connection.Open();

        string sql="SELECT ID, NAME FROM GUESTS";

        using var command= new MySqlCommand(sql, connection);
        using var reader= command.ExecuteReader();

        while (reader.Read())
        {
            Guest guest= new Guest
            {
                Id = reader.GetInt32("ID"),
                Name = reader.GetString("Name")
            };
            guests.Add(guest);
        }
        return guests;
    }
    //hämta en gäst från databasen med hjälv av ID, om ingen gäst hittas returnera null
    public Guest? GetById(int Id)
    {
        using var connection= _database.GetConnection();
        connection.Open();
        string sql = "SELECT ID, Name FROM Guests WHERE ID = @id";

        using var command= new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", Id);
        using var reader= command.ExecuteReader();
        if (reader.Read())
        {
            return new Guest
            {
                Id= reader.GetInt32("ID"),
                Name = reader.GetString("Name")
            };
        }
        return null;

    }
    //spara en ny gäst
    public void Add(Guest guest)
    {
        using var connection= _database.GetConnection();
        connection.Open();
        string sql = "insert into Guests (Name) values (@name)";

        using var command= new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", guest.Name);
        command.ExecuteNonQuery();

        guest.Id= (int)command.LastInsertedId;
    }
}

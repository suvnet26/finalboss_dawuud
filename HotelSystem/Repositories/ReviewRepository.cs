using MySqlConnector;
using HotelSystem.Data;
using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;

namespace HotelSystem.Repositories;

// Den här klassen pratar med tabellen Reviews (recensioner)
public class ReviewRepository : IReviewRepository
{
    private readonly DatabaseConnection _database;

    public ReviewRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Hämta alla recensioner, med bokningskoden (JOIN)
    public List<Review> GetAll()
    {
        List<Review> reviews = new List<Review>();
        using var connection = _database.GetConnection();
        connection.Open();

        string sql = "SELECT r.ID, r.Comments, r.Grade, r.BookingId, b.BookingCode " +
                     "FROM Reviews r JOIN Bookings b ON b.ID = r.BookingId " +
                     "ORDER BY r.ID";

        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Review review = new Review();
            review.Id = reader.GetInt32("ID");
            review.Grade = reader.GetInt32("Grade");
            review.BookingId = reader.GetInt32("BookingId");
            review.BookingCode = reader.GetString("BookingCode");

            // Comments kan vara NULL i databasen
            if (reader["Comments"] != DBNull.Value)
            {
                review.Comments = reader.GetString("Comments");
            }
            reviews.Add(review);
        }
        return reviews;
    }

    // Hämta recensionen för en bokning, eller null om det inte finns någon
    public Review? GetByBookingId(int bookingId)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string sql = "SELECT r.ID, r.Comments, r.Grade, r.BookingId, b.BookingCode " +
                     "FROM Reviews r JOIN Bookings b ON b.ID = r.BookingId " +
                     "WHERE r.BookingId = @bookingId";

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@bookingId", bookingId);
        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            Review review = new Review();
            review.Id = reader.GetInt32("ID");
            review.Grade = reader.GetInt32("Grade");
            review.BookingId = reader.GetInt32("BookingId");
            review.BookingCode = reader.GetString("BookingCode");
            if (reader["Comments"] != DBNull.Value)
            {
                review.Comments = reader.GetString("Comments");
            }
            return review;
        }
        return null;
    }

    // Spara en ny recension
    public void Add(Review review)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string sql = "INSERT INTO Reviews (Comments, Grade, BookingId) " +
                     "VALUES (@comments, @grade, @bookingId)";

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@comments", review.Comments);
        command.Parameters.AddWithValue("@grade", review.Grade);
        command.Parameters.AddWithValue("@bookingId", review.BookingId);
        command.ExecuteNonQuery();

        review.Id = (int)command.LastInsertedId;
    }
}
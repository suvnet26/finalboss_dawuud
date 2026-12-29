
using MySqlConnector;

public class ReviewRepository
{
    private Database db;
    public ReviewRepository(Database database)
    {
        db = database;
    }
    //Spara en recensiion för en bokning
    public void AddReview(int bookingId, int rating, string comment)
    {
        string sql = "insert into Reviews (BookingId, Rating, Comment, CreatedAt) " +
        "values (@BookingId, @Rating, @Comment, NOW())";

        using (var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@BookingId", bookingId);
            command.Parameters.AddWithValue("@Rating", rating);
            command.Parameters.AddWithValue("@Comment", comment);
            command.ExecuteNonQuery();
        }
    }
    //Hämtar alla recensioner med gästen namn
    public List<Review> GetAllReviews()
    {
        string sql = "select rv.ReviewId, rv.BookingId, g.Name as GuestName, rv.Rating,        rv.Comment, rv.CreatedAt " + 
        "from Reviews rv " +
        "join Bookings b on rv.BookingId = b.BookingId " +
        "join Guests g on b.GuestId = g.GuestId " +
        "order by rv.CreatedAt desc";
        List<Review> reviews = new List<Review>();

        using(var connection = db.CreateConnection())
        {
            connection.Open();
            var command = new MySqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Review review = new Review();
                review.ReviewId = reader.GetInt32("ReviewId");
                review.BookingId = reader.GetInt32("BookingId");
                review.Comment = reader.GetString("Comment");
                review.GuestName = reader.GetString("GuestName");
                review.Rating = reader.GetInt32("Rating");
                review.CreatedAt = reader.GetDateTime("CreatedAt");
                reviews.Add(review);
            }
        }
        return reviews;
    }
}
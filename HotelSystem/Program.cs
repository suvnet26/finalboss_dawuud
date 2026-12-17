
using System;
using System.Text;
using HotelSystem.Data;
using HotelSystem.Repositories;
using HotelSystem.Repositories.Interfaces;
using HotelSystem.Services;
using HotelSystem.UI;

// Program.cs är startpunkten för hotellprogrammet.
// Här skapas alla delar och kopplas ihop.

// Gör att å, ä och ö visas rätt i konsolen
Console.OutputEncoding = Encoding.UTF8;

// 1. Skapa databasanslutningen
DatabaseConnection database = new DatabaseConnection();

// 2. Kontrollera att databasen går att ansluta till
try
{
    using var connection = database.GetConnection();
    connection.Open();

    Console.WriteLine("Anslutning till databasen lyckades!");
}
catch (Exception ex)
{
    Console.WriteLine("Kunde inte ansluta till databasen.");
    Console.WriteLine($"Felmeddelande: {ex.Message}");
    return;
}

// 3. Skapa repositories
// Repositories hämtar och sparar information i databasen.
IRoomTypeRepository roomTypeRepository = new RoomTypeRepository(database);
IRoomRepository roomRepository = new RoomRepository(database);
IGuestRepository guestRepository = new GuestRepository(database);
IStaffRepository staffRepository = new StaffRepository(database);
IBookingRepository bookingRepository = new BookingRepository(database);
IReviewRepository reviewRepository = new ReviewRepository(database);

// 4. Skapa services
// Services innehåller programmets affärsregler.
RoomService roomService = new RoomService(
    roomRepository,
    roomTypeRepository
);

BookingService bookingService = new BookingService(
    bookingRepository,
    roomRepository,
    guestRepository,
    staffRepository
);

ReviewService reviewService = new ReviewService(
    reviewRepository,
    bookingRepository
);

// 5. Starta huvudmenyn
MainMenu menu = new MainMenu(
    roomService,
    bookingService,
    reviewService
);

menu.Run();

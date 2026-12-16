using System.Text;
using HotelSystem.Data;
using HotelSystem.Repositories;
using HotelSystem.Repositories.Interfaces;
using HotelSystem.Services;
using HotelSystem.UI;

// Program.cs är "startknappen": den skapar alla delar och kopplar ihop dem.
// Här finns inga regler och ingen SQL.

// Gör att å, ä och ö visas rätt i konsolen
Console.OutputEncoding = Encoding.UTF8;

// 1. Databasanslutningen
DatabaseConnection database = new DatabaseConnection();

// 2. Repositories pratar med databasen. Vi använder dem via sina interfaces.
IRoomTypeRepository roomTypeRepository = new RoomTypeRepository(database);
IRoomRepository roomRepository = new RoomRepository(database);
IGuestRepository guestRepository = new GuestRepository(database);
IStaffRepository staffRepository = new StaffRepository(database);
IBookingRepository bookingRepository = new BookingRepository(database);
IReviewRepository reviewRepository = new ReviewRepository(database);

// 3. Services har reglerna. De får repositories i konstruktorn.
RoomService roomService = new RoomService(roomRepository, roomTypeRepository);
BookingService bookingService = new BookingService(bookingRepository, roomRepository, guestRepository, staffRepository);
ReviewService reviewService = new ReviewService(reviewRepository, bookingRepository);

// 4. Menyn startar
MainMenu menu = new MainMenu(roomService, bookingService, reviewService);
menu.Run();

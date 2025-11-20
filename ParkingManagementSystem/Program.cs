using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ParkingManagementSystem.Abstractions;
using ParkingManagementSystem.Data;
using ParkingManagementSystem.Implementations;

namespace ParkingManagementSystem
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<ParkingDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            using var database = new ParkingDbContext(optionsBuilder.Options);

            await database.Database.MigrateAsync();

            IPaymentService paymentService = new PaymentService();
            IBookingService bookingService = new BookingService(paymentService, database);

            try
            {
                Console.WriteLine("=== Parking Management System ===\n");

                Guid siteId = Guid.Parse("7c8d24cf-0f3c-4d3f-8014-0b44b0cbbc43");
                DateTime startTime = DateTime.UtcNow.AddHours(1);
                DateTime endTime = startTime.AddHours(3);
                string plateNumber = "ABC123";
                string cardNumber = "1234567890123456";

                Console.WriteLine($"Booking parking for plate: {plateNumber}");
                Console.WriteLine($"Site: {siteId}");
                Console.WriteLine($"From: {startTime}");
                Console.WriteLine($"To: {endTime}");
                Console.WriteLine($"Duration: {(endTime - startTime).TotalHours} hours\n");

                string ticketId = await bookingService.BookParkingAsync(plateNumber, siteId, startTime, endTime, cardNumber);

                Console.WriteLine($"Booking successful!");
                Console.WriteLine($"Ticket ID: {ticketId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

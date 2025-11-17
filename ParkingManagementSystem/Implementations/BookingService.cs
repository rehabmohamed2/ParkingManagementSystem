using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagementSystem.Abstractions;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Implementations
{
    internal class BookingService : IBookingService
    {
        private readonly IPaymentService _paymentService;
        private readonly IDataBase _database;
        public BookingService(IPaymentService paymentService, IDataBase database)
        {
            _paymentService = paymentService;
            _database = database;
        }

        public async Task<string> BookParkingAsync(string plateNumber, Guid siteId, DateTime from, DateTime to, string cardNumber)
        {
            DateTime startTimeUtc = from.ToUniversalTime();
            DateTime endTimeUtc = to.ToUniversalTime();

            ValidateBooking(plateNumber, siteId, startTimeUtc, endTimeUtc);

            Site selectedSite = GetSite(siteId);
            Tariff siteTariff = GetTariff(siteId);
            Guid tariffId = siteTariff?.Id ?? Guid.Empty;

            decimal totalPrice = 0;
            if (siteTariff != null)
            {
                totalPrice = siteTariff.Calculate(TimeOnly.FromDateTime(startTimeUtc), TimeOnly.FromDateTime(endTimeUtc));
            }

            if (totalPrice > 0)
            {
                PaymentResult paymentResult = await _paymentService.ProcessPaymentAsync(cardNumber, totalPrice);
                if (!paymentResult.IsSuccessful)
                {
                    throw new Exception("Payment failed. Booking cannot be completed.");
                }
            }

            Ticket newTicket = Ticket.Create(plateNumber, startTimeUtc, endTimeUtc, totalPrice, selectedSite.Id, selectedSite.Lat, selectedSite.Long, tariffId);

            await _database.SaveTicket(newTicket);

            return newTicket.Id.ToString();
        }

        private void ValidateBooking(string plateNumber, Guid siteId, DateTime from, DateTime to)
        {
            if (from >= to)
            {
                throw new Exception("Start time must be before end time.");
            }

            DateTime currentUtcTime = DateTime.UtcNow;
            if (from < currentUtcTime)
            {
                throw new Exception("Cannot book parking for past times.");
            }

            Site requestedSite = GetSite(siteId);
            if (requestedSite == null)
            {
                throw new Exception("Site does not exist.");
            }

            TimeSpan bookingDuration = to - from;
            if (bookingDuration.TotalHours > 24)
            {
                throw new Exception("Maximum booking duration is 24 hours.");
            }
        }

        private Site GetSite(Guid siteId)
        {
            return _database.GetSites(null).FirstOrDefault(s => s.Id == siteId)
                ?? throw new Exception("Site not found.");
        }

        private Tariff GetTariff(Guid siteId)
        {
            return _database.GetTariffs(null).FirstOrDefault(t => t.Site.Id == siteId);
        }

    }
}

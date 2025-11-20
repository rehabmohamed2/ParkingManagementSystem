using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagementSystem.Models
{
    public class Ticket
    {
        private Ticket() { }

        public Ticket(Guid id, string plateNumber, DateTime from, DateTime to, decimal price, bool isExtend, Guid siteId, string lat, string lng, Guid tariffId)
        {
            Id = id;
            PlateNumber = plateNumber;
            From = from;
            To = to;
            Price = price;
            IsExtend = isExtend;
            SiteId = siteId;
            Lat = lat;
            Long = lng;
            TariffId = tariffId;
        }

        public Guid Id { get; private set; }
        public string PlateNumber { get; private set; } = string.Empty;
        public DateTime From { get; private set; }
        public DateTime To { get; private set; }
        public decimal Price { get; private set; }
        public bool IsExtend { get; private set; }
        public Guid SiteId { get; private set; }
        public string Lat { get; private set; } = string.Empty;
        public string Long { get; private set; } = string.Empty;
        public Guid TariffId { get; private set; }

        public Site Site { get; private set; } = null!;
        public Tariff Tariff { get; private set; } = null!;

        public static Ticket Create(string plateNumber, DateTime from, DateTime to, decimal price, Guid siteId, string lat, string lng, Guid tariffId)
        {
            return new Ticket(Guid.NewGuid(), plateNumber, from, to, price, false, siteId, lat, lng, tariffId);
        }

        public Ticket Extend(DateTime newTo, decimal additionalPrice)
        {
            return new Ticket(this.Id, this.PlateNumber, this.To, newTo, additionalPrice, true, this.SiteId, this.Lat, this.Long, this.TariffId);
        }

        public bool IsExtendable()
        {
            DateTime currentTime = DateTime.UtcNow;
            TimeSpan timeSinceExpiration = currentTime - To;
            TimeSpan gracePeriod = TimeSpan.FromMinutes(10);

            return timeSinceExpiration.TotalMinutes <= gracePeriod.TotalMinutes && timeSinceExpiration.TotalMinutes >= 0;
        }
    }
}

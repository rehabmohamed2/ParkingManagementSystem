using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagementSystem.Models
{
    public class Tariff
    {
        private Tariff() { }

        public Tariff(Guid id, Guid siteId, decimal firstHour, decimal additionalHour)
        {
            Id = id;
            SiteId = siteId;
            FirstHour = firstHour;
            AdditionalHour = additionalHour;
        }

        public Guid Id { get; private set; }
        public Guid SiteId { get; private set; }
        public decimal FirstHour { get; private set; }
        public decimal AdditionalHour { get; private set; }

        public Site Site { get; private set; } = null!;
        public ICollection<Ticket> Tickets { get; private set; } = new List<Ticket>();

        public decimal Calculate(TimeOnly from, TimeOnly to)
        {
            TimeSpan duration = to - from;
            double totalHours = Math.Ceiling(duration.TotalHours);

            if (totalHours <= 0)
                return 0;

            if (totalHours <= 1)
                return FirstHour;

            decimal firstHourPrice = FirstHour;
            decimal additionalHoursPrice = (decimal)(totalHours - 1) * AdditionalHour;

            return firstHourPrice + additionalHoursPrice;
        }
    }
}

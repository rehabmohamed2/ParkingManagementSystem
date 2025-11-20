using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagementSystem.Models
{
    public class Site
    {
        private Site() { }

        public Site(Guid id, string name, string lat, string @long)
        {
            Id = id;
            Name = name;
            Lat = lat;
            Long = @long;
        }

        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Lat { get; private set; } = string.Empty;
        public string Long { get; private set; } = string.Empty;

        public ICollection<Tariff> Tariffs { get; private set; } = new List<Tariff>();
        public ICollection<Ticket> Tickets { get; private set; } = new List<Ticket>();
    }
}

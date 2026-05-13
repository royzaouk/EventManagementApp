using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign1_RoyZaouk
{
    public class Event
    {
        public string EventName { get; set; }
        public string EventDate { get; set; }
        public string Country { get; set; }
        public int AvailableSeats { get; set; }

        // Constructor
        public Event(string eventName, string eventDate, string country, int availableSeats)
        {
            EventName = eventName;
            EventDate = eventDate;
            Country = country;
            AvailableSeats = availableSeats;
        }

        // Override ToString
        public override string ToString()
        {
            return EventName + " | " + EventDate + " | " + Country + " | Seats: " + AvailableSeats;
        }
    }
}

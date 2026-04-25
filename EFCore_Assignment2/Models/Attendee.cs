using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EFCore_Assignment2.Models
{
    public class Attendee
    {
        public Attendee()
        {
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        // Derived property wont be mapped to the database, it will be calculated on the fly
        public string HomeAddress { get; set; }
        // a credential uniquely numbered per attendee, stamped with the date it was issued

        public Badge Badge { get; set; }

        public List<EventsAttendees> EventsAttendees { get; set; }

    }
}

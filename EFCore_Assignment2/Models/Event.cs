using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_Assignment2.Models
{
    public class Event
    {
        public Event()
        {

        }

        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendance { get; set; }

        public List<Event>? Sessions { get; set; }
        public int? ParentEventId { get; set; }
        public Event? ParentEvent { get; set; }
        public List<EventsAttendees> EventsAttendees { get; set; }
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }

    }
}

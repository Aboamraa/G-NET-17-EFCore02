using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_Assignment2.Models
{
    public class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string RepresentedOrganization { get; set; }
        public bool Verified { get; set; } = false;
        public OrganizerProfile OrganizerProfile { get; set; }

        public List<Event> Events { get; set; }
        public Organizer() { }

    }
}

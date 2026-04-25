using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_Assignment2.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }
        public string Bio { get; set; }
        public string WebsiteLink { get; set; }
        public string Logo { get; set; }
        public int OrganizerId { get; set; }

        public Organizer Organizer { get; set; }
    }
}

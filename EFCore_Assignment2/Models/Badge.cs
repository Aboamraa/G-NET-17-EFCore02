using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_Assignment2.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string Credential { get; set; }
        public DateTime IssuedDate { get; set; }
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}

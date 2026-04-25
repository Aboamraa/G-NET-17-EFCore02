using EFCore_Assignment2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_Assignment2.Configuration
{
    public class EventsAttendeesConfiguration : IEntityTypeConfiguration<EventsAttendees>
    {
        public void Configure(EntityTypeBuilder<EventsAttendees> builder)
        {
            builder.HasKey(ea => new { ea.EventId, ea.AttendeeId });

            builder.HasOne(ea => ea.Event)
                   .WithMany(e => e.EventsAttendees)
                   .HasForeignKey(ea => ea.EventId);

            builder.HasOne(ea => ea.Attendee)
                   .WithMany(a => a.EventsAttendees)
                   .HasForeignKey(ea => ea.AttendeeId);

            builder.Property(ea => ea.IssuedDate)
                   .HasDefaultValueSql("GETDATE()")
                   .IsRequired();

            
        }
    }
}
